# dsh-toolbox-bridge 1.3.0-beta1

DSH 工具箱（DSH Toolbox）的宿主侧桥接插件。它和工具箱版本号保持一致。

- `lib/index.js`：Cordis 宿主插件，开一个只绑定 `127.0.0.1` 的 HTTP 服务
- 令牌写到 `%LOCALAPPDATA%\dsh-toolbox\bridge.json`（port / token / version / pid）
- 监听 `agent/assistant-stream`（文本增量、`end` 帧）和 `approval/request`
- `POST /send` 调用 `sessionController.prompt` 把一行文字送进指定会话
- `approval/request` 只在工具箱最近 15 秒内轮询过时才接管；接管后有 12 秒租约，
  无人应答、请求被取消或工具箱掉线都会 `next()` 交回 DSH 桌面弹窗
- 版本号与工具箱一致：`1.3.0-beta1`

## 安装

```powershell
powershell -ExecutionPolicy Bypass -File .\install.ps1
```

脚本会把插件复制到 `~/.dsh/profiles/desktop/node_modules/dsh-toolbox-bridge`，
在 `package.json` 里登记依赖和 `dsh.profile.bundles`，并先备份 package.json。
**然后重启 DSH**。卸载用 `uninstall.ps1`。

## 本地测试

不启动 DSH，用桩 ctx 跑：

```powershell
node test\harness.mjs
```

覆盖：令牌鉴权、发送、流式事件、授权事件、允许/拒绝、重复应答、
12 秒租约交回 `next()`、abort 取消、dispose 清理 bridge.json。
