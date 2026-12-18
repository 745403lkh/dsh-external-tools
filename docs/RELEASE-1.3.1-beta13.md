## v1.3.1-beta13 — 其它对话的授权 / 完成也弹通知

### 中文

**修复**
- 桥接插件 `session/event` 监听加 `{ global: true }`，其它对话的 `turn/end`、`tool/call`、`tool/result` 都能收到；按 `sessionId:seq:type` 去重
- `BridgeService` 去掉「只认最近流式输出会话」的过滤：任意会话的 `turn/end(completed)` 都弹任务完成 Toast；授权请求本来就对所有会话生效
- 同时跑多个对话不再漏完成通知

**说明**
- 版本 `1.3.1-beta13`；桥接插件有改动，**需更新 store 并重启 DSH**

### English

Bridge `session/event` listener now global (deduped by seq) and `BridgeService` no longer filters completion toasts to the last streaming session: any conversation's approval or completed turn notifies. `1.3.1-beta13`; bridge changed — restart DSH.

### 运行要求 / Requirements

- Windows 10（1809+）/ 11，DSH 0.3.0-rc.1 及以上

### 许可 / License

MIT
