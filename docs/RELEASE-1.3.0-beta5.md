## v1.3.0-beta5 — 设置界面、可调大小/透明度的悬浮窗、复用会话选择器

### 中文

**新增**
- 工具箱左侧多了「设置」：通知开关、悬浮窗透明度 30%–100%、字号 10–20 px、点击穿透；改动立刻生效并存到 `hud.json`
- 悬浮窗可以拖边缘调大小（右下角拖拽角），大小和位置会记住
- 透明度可在设置里滑杆调整

**改动**
- 通知开关从悬浮窗头部移走，只在工具箱「设置」里
- 悬浮窗「隐藏」按钮改为「关闭」
- HUD 的会话切换改成头部「切换会话」按钮，弹出的选择窗口**复用 `WorkspaceSessionPicker`**（与修复工具同一个控件）；当前会话显示在 HUD 顶部一行

**说明**
- 版本 `1.3.0-beta5`（工具箱 + 桥接插件同号）
- 只改了电脑端 UI

### English

**Added**
- "设置" in the toolbox: notifications, HUD opacity 30–100%, font size 10–20 px, click-through; applies immediately, saved in `hud.json`
- Resizable HUD (drag edges, size grip), size and position remembered
- Opacity slider

**Changed**
- Notification toggle removed from the HUD header (now only in settings)
- HUD "隐藏" → "关闭"
- Conversation switching uses a "切换会话" button that opens a dialog reusing `WorkspaceSessionPicker` (same control as the repair window); current session title shows on a HUD line

**Notes**
- `1.3.0-beta5` for toolbox and bridge plugin; desktop UI only

### 运行要求 / Requirements

- Windows 10 / 11，DSH 0.3.0-rc.1 及以上
- 单文件 EXE；HUD 需要安装桥接插件
- `highestAvailable` manifest：管理员账号启动会请求 UAC

### 许可 / License

MIT。WPF / .NET 由 Microsoft 以 MIT 许可证提供。
