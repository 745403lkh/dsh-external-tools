## v1.3.1-beta14 — 完成 / 授权通知加上会话名

### 中文

**新增**
- 任务完成 Toast：`任务完成 · <会话名>`（拿不到标题时为 `任务完成`）
- 授权 Toast：`需要授权 · <会话名>`，第二行 `<工具名> · <原因> · N 秒内未处理将交回 DSH 窗口`（拿不到标题时保持原样式）
- 会话名由事件里的 `sessionId` 在 `sessions/<工作区>/<sessionId>/session.v4.jsonl.zstd` 里用 `ReadTitle` 读取（用户改名优先），后台线程解析

**说明**
- 版本 `1.3.1-beta14`（桥接插件同号，无接口改动）

### English

Toasts now include the conversation title: completion `任务完成 · <title>`, approval `需要授权 · <title>` with tool/reason/countdown on line 2. `1.3.1-beta14`.

### 运行要求 / Requirements

- Windows 10（1809+）/ 11，DSH 0.3.0-rc.1 及以上

### 许可 / License

MIT
