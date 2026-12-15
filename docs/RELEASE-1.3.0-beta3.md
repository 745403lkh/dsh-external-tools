## v1.3.0-beta3 — 悬浮窗可用性：会话切换 / 状态胶囊 / 通知开关

### 中文

beta3 针对悬浮窗的实际使用体验：能切换会话、能关通知、主窗口能一眼看到桥接插件状态；桥接插件卡片也有了 logo 和双语说明。

**新增**
- 悬浮窗顶部会话下拉：最近 20 个会话（标题 + 时间），切换后回填最近 8 条 user/assistant 文本；Enter 发送到所选会话
- 悬浮窗头部「通知：开 / 关」开关（写 `hud.json`）：关闭后桥接插件不再接管 `approval/request`，DSH 桌面弹窗照常；完成气泡也不弹
- 主窗口右上角 **桥接插件状态胶囊**：运行中（绿）/ 未运行（红）/ 未安装（灰），每 2 秒 `/health` 只读探测
- 桥接插件卡片：`icon: ./icon.png` + 中英双语 description

**改进**
- 左侧导航可滚动，窗口高度不足时不再裁掉底部信息

**移除**
- 左侧「桥接插件：安装/卸载」按钮 —— 卸载用 DSH 插件详情的「卸载」

**说明**
- 工具箱与桥接插件版本一致：`1.3.0-beta3`，本地测试包
- 已安装用户：把新 `bridge/` 覆盖到 `%LOCALAPPDATA%\dsh-toolbox\bridge\` 后重启 DSH（或重跑 `bridge\install.ps1`）

### English

beta3 is about how the HUD is actually used: switch conversations, turn notifications off, and see the bridge status at a glance.

**Added**
- Conversation dropdown at the top of the HUD: the 20 most recent sessions (title + time); switching loads the last 8 user/assistant text messages; Enter sends to the selected session
- "通知：开 / 关" toggle in the HUD header (saved in `hud.json`): when off the bridge stops claiming `approval/request`, so the DSH desktop prompt answers as before, and completion balloons are suppressed
- Bridge status capsule at the top-right of the main window: running (green) / not running (red) / not installed (grey), probed via `/health` every 2 s
- Bridge plugin card: `icon: ./icon.png` and a bilingual description

**Changed**
- The left navigation scrolls when the window is short

**Removed**
- The "桥接插件：安装/卸载" sidebar button — uninstall from the DSH plugin detail page

**Notes**
- Toolbox and bridge plugin are both `1.3.0-beta3`, local test build
- Already installed: copy the new `bridge/` over `%LOCALAPPDATA%\dsh-toolbox\bridge\` and restart DSH, or re-run `bridge\install.ps1`

### 运行要求 / Requirements

- Windows 10 / 11，DSH 0.3.0-rc.1 及以上
- 单文件 EXE；HUD 需要安装桥接插件
- `highestAvailable` manifest：管理员账号启动会请求 UAC

### 许可 / License

MIT。WPF / .NET 由 Microsoft 以 MIT 许可证提供。自包含单文件包含 .NET 运行时，分发时需保留 `dotnet-LICENSE.txt` 与 `dotnet-ThirdPartyNotices.txt`。本项目与 Microsoft 无隶属或官方背书关系。
