## v1.3.1 — 通知改用 Windows 原生 Toast、托盘与设置整理

### 中文

**界面**
- 左侧导航新增「悬浮窗 HUD」；总览的「悬浮窗 HUD」卡片拆成两块：左区点击直接打开悬浮窗，右区齿轮进悬浮窗设置
- 悬浮窗设置集中到该页面：内容详细度、字体颜色、背景颜色、文字深浅、透明背景、透明度、字号、点击穿透、8 个快捷键
- 左侧「设置」窗口集中：通知开关、语言（跟随系统 / 中文 / English）、关于（版本号 + 打开关于页）；左侧不再单列「语言」「关于」
- 左侧「设置」下方新增「退出」按钮

**通知（Windows 原生 Toast）**
- 任务完成和授权请求改用 Windows 原生 Toast（WinRT），左侧图标用工具箱图标
- 授权 Toast 带「允许 / 拒绝」按钮，显示会话名、工具名、原因和倒计时；点击直接回传 DSH
- 通知带上会话名：`任务完成 · <会话名>` / `需要授权 · <会话名>`
- 桥接连接提升为应用级：只要工具箱进程还在（窗口或托盘后台），关掉悬浮窗也照常弹通知、处理授权
- 任意对话（包括多个同时进行）的授权和完成都会提醒，不再只限悬浮窗当前显示的会话
- 通知开关为关时不弹 Toast、不接管授权

**托盘与退出**
- 右上角 × 改为最小化到托盘，后台继续接收通知；托盘菜单：打开主窗口 / 显示·隐藏悬浮窗 / 切换点击穿透 / 退出，双击托盘恢复
- 左侧「退出」按钮才是真正退出程序

**壁纸**
- 总览页任意位置（包括空白处）右键 → 选择壁纸图片… / 移除壁纸

**修复**
- 授权 Toast 文本行数超限导致不显示
- Toast 按钮点击参数按分号分隔未识别，点「允许 / 拒绝」无效

**兼容性**
- 已在 DSH 0.3.0-rc.4 上实测授权（允许 / 拒绝）与通知；「已验证版本」显示更新为 0.3.0-rc.4

**说明**
- 工具箱与桥接插件版本保持 `1.3.1`
- 授权提示为 Windows 原生 Toast，不再使用自绘确认条或自制 Toast 窗口

### English

**Interface**
- New "悬浮窗 HUD" entry in the left navigation; the overview HUD card is split: left area opens the HUD, right gear opens HUD settings
- HUD settings (detail level, text/background colour, text depth, transparent background, opacity, font size, click-through, 8 hotkeys) live on that page
- The sidebar "设置" window now holds notifications, language (system / 中文 / English) and about
- New "退出" button below Settings in the sidebar

**Notifications (native Windows Toast)**
- Task completion and approval requests use native Windows Toasts (WinRT) with the toolbox icon
- Approval Toasts have 允许 / 拒绝 buttons and show conversation name, tool name, reason and countdown; clicks go straight back to DSH
- Toasts include the conversation title: `任务完成 · <title>` / `需要授权 · <title>`
- The bridge connection is app-level: notifications and approvals keep working when the HUD is closed, as long as the toolbox process runs
- Approvals and completions from any conversation (including concurrent ones) notify
- When the notifications switch is off, no toasts and no claims

**Tray & exit**
- The × button minimizes to the tray and keeps receiving notifications; the tray menu has open main window / show-hide HUD / toggle click-through / exit; double-click restores
- The new 退出 button really exits

**Wallpaper**
- Right-click anywhere on the overview page (including empty space) → choose wallpaper / remove wallpaper

**Fixes**
- Approval toast not showing (too many text lines)
- Toast button arguments are `;`-separated; 允许 / 拒绝 clicks now work

**Compatibility**
- Verified on DSH 0.3.0-rc.4 (approvals allow/deny and notifications tested)

**Notes**
- Toolbox and bridge plugin stay at `1.3.1`

### 运行要求 / Requirements

- Windows 10（1809+）/ 11，DSH 0.3.0-rc.4（0.3.0 系列）
- 单文件 EXE；HUD 与通知需要安装桥接插件 `dsh-toolbox-bridge@1.3.1`：
  `powershell -ExecutionPolicy Bypass -File .\bridge\install.ps1`，或在 DSH 插件安装里输入 `dsh-toolbox-bridge`

### 许可 / License

MIT。包含 CommunityToolkit.WinUI.Notifications（MIT）。
