## v1.3.0-beta6 — 悬浮窗：思考过程 + 操作过程，窗口可放大缩小

### 中文

**新增**
- 悬浮窗对话流现在包含：思考（reasoning 流式）、操作（工具名 + 参数，如 `pwsh {"command":…}`）、结果（工具输出或错误）
- 桥接插件：转发 `reasoning-delta`；监听 `session/event` 的 `tool/call`、`tool/result`
- 窗口可拖四边/四角放大缩小（8 px 边缘、最小 360×150），松手后记住大小

**说明**
- 版本 `1.3.0-beta6`（工具箱 + 桥接插件同号）
- 桥接插件事件协议有扩展：更新 store 里的插件后**重启 DSH**

### English

**Added**
- HUD stream now shows reasoning, tool calls (name + arguments) and tool results
- Bridge forwards `reasoning-delta` and listens to `session/event` for `tool/call` and `tool/result`
- Resize the HUD by dragging edges/corners; size is remembered (min 360×150)

**Notes**
- `1.3.0-beta6` for toolbox and bridge plugin; the bridge event protocol is extended — update the store plugin and restart DSH

### 运行要求 / Requirements

- Windows 10 / 11，DSH 0.3.0-rc.1 及以上
- 单文件 EXE；HUD 需要安装桥接插件
- `highestAvailable` manifest：管理员账号启动会请求 UAC

### 许可 / License

MIT。WPF / .NET 由 Microsoft 以 MIT 许可证提供。
