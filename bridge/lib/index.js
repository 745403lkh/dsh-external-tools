/**
 * dsh-toolbox-bridge — host half of DSH 工具箱 (DSH Toolbox).
 *
 * Runs inside the DSH host (cordis plugin) and exposes a token-protected
 * loopback HTTP API for the standalone toolbox process:
 *
 *   GET  /events?since=<id>   -> assistant deltas, turn end, approval requests
 *   POST /send                -> { sessionId, text, mode? }  one-line prompt
 *   POST /approval            -> { id, outcome }             allowed-once | rejected | cancelled
 *   GET  /health              -> { ok, version, pid }
 *
 * Approvals go through the harness's `approval/request` waterfall. The bridge
 * only claims a request when a toolbox client has polled recently; it leases
 * the decision for `approvalLeaseMs` and delegates with next() when nobody
 * answers, so the desktop prompt still appears. It never allows or denies on
 * its own.
 *
 * The version of this package stays in lockstep with the toolbox.
 */
import http from 'node:http';
import os from 'node:os';
import { randomUUID } from 'node:crypto';
import { mkdirSync, writeFileSync, rmSync, existsSync, readFileSync } from 'node:fs';
import { join } from 'node:path';

export const name = 'dsh-toolbox-bridge';
export const inject = ['sessionController'];
export const VERSION = '1.3.0-beta5';

const MAX_EVENTS = 400;
const DEFAULT_LEASE_MS = 12000;
/** A toolbox client that has not polled for this long no longer owns approvals. */
const CLIENT_FRESH_MS = 15000;

function readJson(req) {
  return new Promise((resolve) => {
    let body = '';
    req.on('data', (chunk) => {
      body += chunk;
      if (body.length > 1048576) req.destroy();
    });
    req.on('end', () => {
      try { resolve(body ? JSON.parse(body) : {}); } catch { resolve({}); }
    });
    req.on('error', () => resolve({}));
  });
}

function sendJson(res, status, value) {
  if (res.writableEnded) return;
  const payload = JSON.stringify(value);
  res.writeHead(status, {
    'content-type': 'application/json; charset=utf-8',
    'content-length': Buffer.byteLength(payload),
    'cache-control': 'no-store',
  });
  res.end(payload);
}

function sessionIdOf(agent) {
  if (!agent) return undefined;
  if (typeof agent === 'string') return agent;
  return agent.session?.id ?? agent.sessionId ?? agent.id;
}

function textOf(request) {
  const value = [request?.displayReason, request?.reason, request?.command]
    .find((item) => typeof item === 'string' && item !== '');
  return value ?? '';
}

export function apply(ctx, config = {}) {
  const leaseMs = Number(config.approvalLeaseMs) > 0 ? Number(config.approvalLeaseMs) : DEFAULT_LEASE_MS;
  const stateDir = join(process.env.LOCALAPPDATA || join(os.homedir(), 'AppData', 'Local'), 'dsh-toolbox');
  const stateFile = join(stateDir, 'bridge.json');
  const token = randomUUID().replace(/-/g, '');
  const events = [];
  const pending = new Map();
  let nextId = 1;
  let lastClientSeen = 0;
  let disposed = false;
  // Toolbox-side "notifications" toggle. When off the bridge does not claim
  // approval/request at all, so the desktop prompt answers as before.
  let notifyEnabled = true;

  function push(event) {
    const item = { id: nextId++, t: Date.now(), ...event };
    events.push(item);
    while (events.length > MAX_EVENTS) events.shift();
    return item;
  }

  // ---- events from the harness -------------------------------------------

  const streamListener = (payload) => {
    try {
      const sessionId = payload?.agent?.session?.id;
      const frame = payload?.frame;
      if (!sessionId || !frame) return;
      if (frame.type === 'end') {
        push({ type: 'turn-end', sessionId });
        return;
      }
      const chunk = frame.chunk;
      if (!chunk) return;
      if (chunk.type === 'text-delta' && typeof chunk.text === 'string' && chunk.text !== '') {
        push({ type: 'assistant-delta', sessionId, text: chunk.text });
      }
    } catch {
      // A malformed frame must never break the host's stream dispatch.
    }
  };

  const approvalListener = async (request, next) => {
    try {
      if (disposed) return await next();
      // No toolbox listening lately: the desktop prompt answers as before.
      if (Date.now() - lastClientSeen > CLIENT_FRESH_MS) return await next();
      if (config.notifyApprovals === false) return await next();
      if (!notifyEnabled) return await next();

      const id = randomUUID();
      const sessionId = sessionIdOf(request?.agent) ?? null;
      const toolName = typeof request?.toolName === 'string' ? request.toolName : '';
      const reason = textOf(request);
      const signal = request?.signal;

      const outcome = await new Promise((resolve) => {
        let settled = false;
        const finish = (value) => {
          if (settled) return;
          settled = true;
          clearTimeout(timer);
          try { signal?.removeEventListener?.('abort', onAbort); } catch { }
          pending.delete(id);
          if (value === undefined) {
            push({ type: 'approval-ended', approvalId: id, outcome: 'delegated' });
            Promise.resolve(next()).then(resolve, () => resolve('rejected'));
          } else {
            push({ type: 'approval-ended', approvalId: id, outcome: value });
            resolve(value);
          }
        };
        const onAbort = () => finish('cancelled');
        const timer = setTimeout(() => finish(undefined), leaseMs);
        if (signal) {
          if (signal.aborted) { finish('cancelled'); return; }
          signal.addEventListener('abort', onAbort, { once: true });
        }
        pending.set(id, { finish });
        push({
          type: 'approval',
          approvalId: id,
          sessionId,
          toolName,
          reason,
          expiresAt: Date.now() + leaseMs,
        });
      });
      return outcome;
    } catch {
      return await next();
    }
  };

  // ---- loopback HTTP API --------------------------------------------------

  const server = http.createServer(async (req, res) => {
    try {
      const url = new URL(req.url || '/', 'http://127.0.0.1');
      if (url.pathname === '/health') {
        return sendJson(res, 200, { ok: true, name, version: VERSION, pid: process.pid, notifications: notifyEnabled });
      }
      if (req.headers['x-toolbox-token'] !== token) {
        return sendJson(res, 401, { ok: false, error: 'unauthorized' });
      }
      lastClientSeen = Date.now();

      if (url.pathname === '/events' && req.method === 'GET') {
        const since = Number(url.searchParams.get('since') || 0) || 0;
        const list = events.filter((event) => event.id > since);
        return sendJson(res, 200, { ok: true, version: VERSION, lastId: nextId - 1, events: list });
      }

      if (url.pathname === '/config' && req.method === 'POST') {
        const body = await readJson(req);
        if (typeof body.notifications === 'boolean') notifyEnabled = body.notifications;
        push({ type: 'config', notifications: notifyEnabled });
        return sendJson(res, 200, { ok: true, notifications: notifyEnabled });
      }

      if (url.pathname === '/send' && req.method === 'POST') {
        const body = await readJson(req);
        const sessionId = typeof body.sessionId === 'string' ? body.sessionId : '';
        const text = typeof body.text === 'string' ? body.text.trim() : '';
        const mode = body.mode === 'steer' ? 'steer' : 'queue';
        if (!sessionId || !text) {
          return sendJson(res, 400, { ok: false, error: 'sessionId and text are required' });
        }
        try {
          await ctx.sessionController.prompt({
            content: [{ type: 'text', text }],
            requestId: `toolbox-${randomUUID()}`,
            sessionId,
            mode,
          }, new AbortController().signal);
          push({ type: 'user-sent', sessionId, text, mode });
          return sendJson(res, 200, { ok: true });
        } catch (error) {
          return sendJson(res, 500, { ok: false, error: String(error?.message || error) });
        }
      }

      if (url.pathname === '/approval' && req.method === 'POST') {
        const body = await readJson(req);
        const entry = pending.get(body.id);
        if (!entry) return sendJson(res, 404, { ok: false, error: 'not-pending' });
        const outcome = ['allowed-once', 'rejected', 'cancelled'].includes(body.outcome) ? body.outcome : null;
        if (!outcome) return sendJson(res, 400, { ok: false, error: 'invalid outcome' });
        entry.finish(outcome);
        return sendJson(res, 200, { ok: true, outcome });
      }

      return sendJson(res, 404, { ok: false, error: 'not-found' });
    } catch (error) {
      return sendJson(res, 500, { ok: false, error: String(error?.message || error) });
    }
  });

  server.on('clientError', (_error, socket) => { try { socket.destroy(); } catch { } });

  // ---- wiring -------------------------------------------------------------

  let detachStream = () => { };
  let detachApproval = () => { };
  try {
    detachStream = ctx.on('agent/assistant-stream', streamListener, { global: true });
    // `global` + `prepend`: host scope and first in the waterfall, like the WeChat
    // channel. Without prepend the desktop answerer would already be waiting.
    detachApproval = ctx.on('approval/request', approvalListener, { global: true, prepend: true });
  } catch (error) {
    // Registration failure leaves the server off; the toolbox shows "未连接".
    push({ type: 'bridge-error', error: String(error?.message || error) });
  }

  let disposedOnce = false;
  const cleanup = () => {
    if (disposedOnce) return;
    disposedOnce = true;
    disposed = true;
    try { detachStream(); } catch { }
    try { detachApproval(); } catch { }
    for (const [, entry] of pending) {
      try { entry.finish(undefined); } catch { }
    }
    pending.clear();
    try { server.close(); } catch { }
    try {
      if (existsSync(stateFile)) {
        const current = JSON.parse(readFileSync(stateFile, 'utf8'));
        if (current?.token === token) rmSync(stateFile, { force: true });
      }
    } catch { }
  };

  server.listen(0, '127.0.0.1', () => {
    try {
      const address = server.address();
      mkdirSync(stateDir, { recursive: true });
      writeFileSync(stateFile, JSON.stringify({
        name,
        version: VERSION,
        port: address.port,
        token,
        pid: process.pid,
        startedAt: Date.now(),
      }, null, 2), 'utf8');
    } catch (error) {
      try { console.error('[dsh-toolbox-bridge] cannot write bridge.json:', error); } catch { }
    }
  });

  if (typeof ctx.effect === 'function') {
    try { ctx.effect(() => cleanup); } catch { }
  }
  try {
    if (typeof ctx.on === 'function') ctx.on('dispose', cleanup);
  } catch { }
}
