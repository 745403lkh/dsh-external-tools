## v1.3.1-beta5 — 拖图壁纸：改用普通权限启动（asInvoker）

### 中文

**修复**
- `drop.log` 显示注册 API 全部成功，但窗口从未收到 `WM_DROPFILES` —— UIPI 在提权窗口上仍拦截拖放
- `app.manifest` 的 `requestedExecutionLevel` 从 `highestAvailable` 改为 `asInvoker`：默认普通权限启动，不再请求 UAC，资源管理器拖图恢复正常
- 需要管理员权限的操作由安装器/工具自行提权；保留 `WM_DROPFILES`、`drop.log` 和右键「选择壁纸图片…」兜底

**注意**
- 手动「以管理员身份运行」时拖放可能仍被拦，用右键菜单选壁纸

### English

**Fixed**
- app.manifest now uses `asInvoker` (no UAC by default) so Explorer drag-drop into the window works; diagnostics showed the elevated window never received `WM_DROPFILES`
- Kept the WM_DROPFILES handler, drop.log and the right-click picker fallback

### 运行要求 / Requirements

- Windows 10 / 11，DSH 0.3.0-rc.1 及以上
- 单文件 EXE；HUD 需要安装桥接插件

### 许可 / License

MIT
