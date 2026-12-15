# 更新日志 / Changelog

## [1.3.0] - 2026-12-15

1.3.0 正式版：去掉 beta 后缀，工具箱与桥接插件同号 `1.3.0`；桥接插件可按 `dsh-toolbox-bridge` 发布到 npm；未安装/未运行桥接插件时有明确引导。

### 中文

**新增**
- 桥接插件可发布到 npm：`bridge/package.json` 移除 `private`，补 `repository` / `homepage` / `bugs` / `engines`，版本 `1.3.0`
- 主窗口右上角状态胶囊在「未安装」时下方显示：**在插件安装输入 dsh-toolbox-bridge 即可安装桥接插件**
- 未安装或未运行桥接插件时点「悬浮窗 HUD」会提示：**请安装或开启桥接插件**，并附安装方式

**1.3.0 系列汇总**
- 悬浮窗 HUD：对话流、思考过程、工具名/参数/结果；会话切换（复用 WorkspaceSessionPicker）；可调字号/透明度/字号颜色/背景颜色/文字深浅/透明背景；全屏与拖边调节大小；置顶授权确认条 + 自制 Toast 通知
- 工具箱「设置」：通知开关、悬浮窗内容详细度（简洁/标准/详细）、透明度、字号、颜色与预设、透明背景、点击穿透、8 个可调整快捷键
- 桥接插件：`/health`、`/events`、`/send`、`/approval`、`/config`；`agent/assistant-stream`（text/reasoning delta）、`session/event`（tool/call、tool/result、turn/end 带 reason）、`approval/request`
- 修复：install.ps1 / package.json 的 UTF-8 BOM 问题、通知误报漏报、点通知导致 DSH 窗口比例变化、托盘图标

**说明**
- 桥接插件版本与工具箱一致：`1.3.0`
- 发布 npm 前需 `npm login`，在 `bridge/` 目录执行 `npm publish`（先 `npm pack --dry-run` 检查内容）

### English

1.3.0 stable: the beta suffix is gone, toolbox and bridge are both `1.3.0`; the bridge can be published to npm as `dsh-toolbox-bridge`; clearer guidance when the bridge is missing or not running.

**Added**
- Bridge publish metadata: removed `private`, added `repository` / `homepage` / `bugs` / `engines`, version `1.3.0`
- When the bridge is not installed the status capsule shows: **在插件安装输入 dsh-toolbox-bridge 即可安装桥接插件**
- Clicking "悬浮窗 HUD" without a running bridge shows **请安装或开启桥接插件** with install steps

**Notes**
- Publish from `bridge/` with `npm publish` after `npm login` (`npm pack --dry-run` first)

## [1.3.0-beta11] - 2026-12-15

通知修复与美化；悬浮窗固定文字随背景自动变色；字体/背景预设带名字；新增透明背景。

### 中文

**修复**
- 任务完成通知不靠谱：不再用流式 `end` 帧（会在非完成时触发、也可能漏掉）；改为监听 `session/event` 的 `turn/end` 并读取 `reason.kind`——只有 `completed` 才通知，且只对当前会话通知
- 点通知后 DSH 窗口比例/大小乱变：`ShowWindow(SW_RESTORE)` 会取消最大化。现在只在最小化时恢复，否则 `SW_SHOW`
- 托盘图标改用工具箱自己的图标

**新增 / 美化**
- 自定义 **Toast 通知窗口** 代替系统旧气泡（圆角、阴影、应用图标、标题/说明、6 秒自动关、点击回到 DSH）
- 授权弹窗加图标、标题栏样式，圆角与内边距微调
- 悬浮窗的固定文字（标题、状态、按钮、提示、输入框、边框）根据背景明暗自适应（深底浅字 / 浅底深字），固定深浅度
- 颜色预设带中文名字（浅灰、白色、浅蓝… / 深蓝、黑色、深紫…）
- 设置新增 **透明背景**（不显示底色，只显示文字）

**说明**
- 工具箱与桥接插件版本一致：`1.3.0-beta11`；桥接插件 turn-end 现在带 `reason`
- 切换穿透的提示也改用 Toast

### English

Notification fixes and polish; HUD chrome adapts to background lightness; colour presets carry names; transparent background.

**Fixed**
- Completion notifications: no longer from the stream `end` frame; the bridge now pushes `turn/end` from `session/event` with `reason.kind`, and only `completed` for the current session notifies
- Clicking a notification no longer reshapes DSH: `SW_RESTORE` is only used when minimized
- Tray icon now uses the toolbox's own icon

**Added**
- Custom Toast window instead of the plain balloon (rounded, shadow, app icon, title/text, 6 s auto-close, click focuses DSH)
- Approval popup gets the app icon and a tidier header
- HUD chrome text adapts to background luminance
- Colour presets show names (浅灰/白色/…, 深蓝/黑色/…)
- Settings: **透明背景** option

**Notes**
- `1.3.0-beta11`; turn-end events now carry `reason`

## [1.3.0-beta10] - 2026-12-15

悬浮窗外观个性化：字体颜色、背景颜色、文字深浅。

### 中文

**新增**
- 设置 → 「悬浮窗外观」：
  - **字体颜色**：预设色板（浅灰 / 白 / 浅蓝 / 浅绿 / 浅黄 / 粉 / 橙 / 紫），也可直接输入 `#RRGGBB`
  - **背景颜色**：预设色板（深蓝 / 黑 / 深紫 / 深绿 / 深灰 / 深棕 / 藏青 / 紫），也可直接输入 `#RRGGBB`
  - **文字深浅**：滑杆 20–100%，把文字颜色按比例与背景混合（100% 为所选文字色原色，越低越淡）
- 改动立即应用到已打开的悬浮窗；保存到 `hud.json` 的 `TextColor` / `BackgroundColor` / `TextDepth`
- 默认 `#E5E7EB` / `#111827` / 100，与之前外观一致

**说明**
- 工具箱与桥接插件版本一致：`1.3.0-beta10`；桥接插件接口无变化

### English

HUD appearance personalisation: text colour, background colour, text depth.

**Added**
- Settings → "悬浮窗外观": text colour preset swatches or `#RRGGBB` input, background colour presets or hex input, and a 20–100% text-depth slider that blends the text colour toward the background
- Applied immediately; saved as `TextColor` / `BackgroundColor` / `TextDepth` in `hud.json`
- Defaults `#E5E7EB` / `#111827` / 100 match the previous look

**Notes**
- `1.3.0-beta10`, no bridge interface change

## [1.3.0-beta9] - 2026-12-15

悬浮窗加「全屏」按钮；快捷键可在设置里调整，并新增多个悬浮窗快捷键。

### 中文

**新增**
- 悬浮窗头部新增 **「全屏」** 按钮（全屏后变「还原」），全屏也能点到按钮退出；全屏时禁用拖边缩放
- 「设置」新增「悬浮窗快捷键」：8 个快捷键各有修饰键 + 按键下拉，改动立即生效并写入 `hud.json` 的 `Hotkeys`
  - 显示 / 隐藏 `Ctrl+Alt+H`（默认）
  - 全屏 / 还原 `Ctrl+Alt+F`
  - 切换点击穿透 `Ctrl+Alt+T`
  - 切换会话 `Ctrl+Alt+S`
  - 字号放大 `Ctrl+Alt+=`，字号缩小 `Ctrl+Alt+-`
  - 更不透明 `Ctrl+Alt+]`，更透明 `Ctrl+Alt+[`
- 修改快捷键后自动重新注册；全屏时保存的是还原尺寸，不会把全屏大小写进 `hud.json`

**说明**
- 工具箱与桥接插件版本一致：`1.3.0-beta9`；桥接插件接口无变化

### English

HUD gets a Fullscreen button; hotkeys are configurable in settings and several new HUD shortcuts were added.

**Added**
- **全屏** button in the HUD header (becomes 还原 when fullscreen); resizing by edges is disabled while maximized
- Settings → "悬浮窗快捷键": 8 shortcuts, each with modifier and key dropdowns, applied immediately and saved as `Hotkeys` in `hud.json`
  - toggle `Ctrl+Alt+H` (default), fullscreen `Ctrl+Alt+F`, click-through `Ctrl+Alt+T`, switch session `Ctrl+Alt+S`, font + / - `Ctrl+Alt+=` / `Ctrl+Alt+-`, opacity `Ctrl+Alt+]` / `Ctrl+Alt+[`
- Hotkeys re-register on change; while maximized the restored (windowed) bounds are saved

**Notes**
- `1.3.0-beta9`, no bridge interface change

## [1.3.0-beta8] - 2026-12-15

设置里新增「悬浮窗内容详细度」：简洁 / 标准 / 详细。

### 中文

**新增**
- 工具箱「设置」新增「悬浮窗内容详细度」下拉（`hud.json` 的 `Detail` 字段，默认 详细）：
  - **简洁** — 只看对话（你 / AI）
  - **标准** — 加思考与工具名（不含参数、结果）
  - **详细** — 加工具参数与结果
- 修改后已打开的悬浮窗立即重绘

**说明**
- 工具箱与桥接插件版本一致：`1.3.0-beta8`；桥接插件接口无变化

### English

New "HUD content detail" setting: concise / standard / detailed.

**Added**
- Settings: "悬浮窗内容详细度" dropdown (`Detail` in `hud.json`, default detailed):
  - **简洁** — chat only (you / AI)
  - **标准** — plus thinking and tool names (no arguments/results)
  - **详细** — plus tool arguments and results
- An open HUD redraws immediately

**Notes**
- `1.3.0-beta8` for toolbox and bridge plugin; no bridge interface change

## [1.3.0-beta7] - 2026-12-15

设置窗口去掉多余按钮；悬浮窗改为单实例，多次点击不会再打开多个。

### 中文

**改动**
- 「设置」窗口去掉底部的「打开悬浮窗」「关闭」按钮（设置窗口用窗口标题栏关闭；打开悬浮窗用主窗口左侧的「悬浮窗 HUD」）
- 悬浮窗改为单实例：`HudWindow.ShowOrActivate()` 统一管理，主窗口「悬浮窗 HUD」、`--hud` 和任何入口都复用同一个窗口，已打开时只激活
- 关闭悬浮窗后再点「悬浮窗 HUD」会重新创建一个

**说明**
- 工具箱与桥接插件版本号一致：`1.3.0-beta7`；桥接插件接口无变化
- 设置窗口高度改为 300

### English

Removed the redundant buttons from the settings window; the HUD is now single-instance.

**Changed**
- Settings window: the bottom "打开悬浮窗" and "关闭" buttons are gone (close the settings window with its title bar; open the HUD from the main window's "悬浮窗 HUD")
- HUD single instance: `HudWindow.ShowOrActivate()` is used by the main window's button, `--hud`, and any other entry; an open HUD is only activated
- After closing the HUD, "悬浮窗 HUD" creates a fresh one

**Notes**
- Toolbox and bridge plugin both `1.3.0-beta7`; no bridge interface change

## [1.3.0-beta6] - 2026-12-15

悬浮窗用于看 DSH 操作电脑的详情：新增思考过程与操作过程（工具调用 + 结果）；窗口可拖边缘放大缩小。

### 中文

**新增**
- HUD 对话流里加入：**💭 思考**（reasoning 流式文本）、**🔧 操作 <工具名>**（工具名 + 参数，如 `pwsh {"command":…}`）、**↳ 结果**（工具输出或错误）
- 桥接插件 `agent/assistant-stream` 增加 `reasoning-delta` 转发；新增 `ctx.on('session/event')` 监听，把 `tool/call`、`tool/result`（含错误）推给工具箱；跳过 30 秒以前的回放事件
- HUD 保留最近 60 条记录、显示最近 40 条；思考/结果/参数各有截断长度
- 窗口大小调整：拖四边或四角（8 px 边缘，光标变 ←→/↑↓/斜向），最小 360×150；松手后记住大小。气泡/穿透/关闭等按钮不变
- `BridgeEvent` 增加 `CallId`、`Name`、`Arguments`

**说明**
- 工具箱与桥接插件版本一致：`1.3.0-beta6`；桥接插件有接口扩展（新事件类型），需要同时更新 store 里的插件并重启 DSH
- 观察：`session/event` 事件的时间戳若超过 30 秒会被丢弃，避免打开时刷出旧历史

### English

The HUD now shows what DSH is doing: reasoning and tool activity (calls + results), and the window can be resized from its edges.

**Added**
- HUD stream entries: **💭 思考** (streaming reasoning), **🔧 操作 <tool>** (tool name + arguments), **↳ 结果** (tool output or error)
- Bridge forwards `reasoning-delta` from `agent/assistant-stream`; listens to `session/event` for `tool/call` and `tool/result` (with error); skips replayed events older than 30 seconds
- HUD keeps the last 60 entries and renders the last 40, with per-kind truncation
- Resize by dragging any edge/corner (8 px hit zone, resize cursors, min 360×150); size is remembered
- `BridgeEvent` adds `CallId`, `Name`, `Arguments`

**Notes**
- Toolbox and bridge plugin both `1.3.0-beta6`; the bridge event protocol is extended — update the store plugin and restart DSH

## [1.3.0-beta5] - 2026-12-15

悬浮窗与设置整理：通知开关搬到工具箱的设置界面；HUD 头部「隐藏」改「关闭」；悬浮窗可拖动调大小；会话切换复用修复工具的会话选择器；透明度可调。

### 中文

**新增**
- 工具箱左侧新增「设置」窗口：通知开关、悬浮窗透明度（30%–100%）、字号（10–20 px）、点击穿透，改动立即生效并写入 `hud.json`；可从这里打开悬浮窗
- 悬浮窗可拖动边缘调整大小（带右下角拖拽角），大小和位置自动记住
- HUD 透明度可调（设置里滑杆，30%–100%）

**改动**
- 通知开关从 HUD 头部移除，只放在工具箱的「设置」里（HUD 不再有「通知：开/关」按钮）
- HUD 头部「隐藏」按钮改为「关闭」
- HUD 会话切换不再用下拉框，改为头部「切换会话」按钮，弹出**复用 `WorkspaceSessionPicker`**（与修复工具同一个控件）的选择窗口：工作区、搜索、会话列表都在；当前会话标题显示在 HUD 顶部一行
- `HudPrefs` 抽成共享类（`HudPrefs.cs`），HUD 与设置窗口共用 `hud.json`，保存时通知已打开的 HUD 立即应用

**说明**
- 工具箱与桥接插件版本一致：`1.3.0-beta5`
- 只改电脑端 UI，桥接插件仅版本号同步（无接口变化）

### English

Notification toggle moved into a toolbox settings window; HUD "隐藏" is now "关闭"; the HUD is resizable; conversation switching reuses the repair window's session picker; opacity is adjustable.

**Added**
- New "设置" window from the toolbox sidebar: notification toggle, HUD opacity (30–100%), font size (10–20 px), click-through; changes apply immediately and save to `hud.json`; can open the HUD from here
- HUD is resizable by dragging its edges (size grip bottom-right); size and position are remembered
- Opacity adjustable from the settings slider (30–100%)

**Changed**
- The notification toggle is no longer in the HUD header — only in the toolbox's "设置" window (the "通知：开/关" button is gone)
- The HUD "隐藏" button is now "关闭"
- HUD conversation switching is no longer a dropdown: the header's "切换会话" button opens a dialog that **reuses `WorkspaceSessionPicker`** (same control as the repair window): workspace, search and session list included; the current session title shows on a HUD line
- `HudPrefs` is now a shared class (`HudPrefs.cs`); HUD and settings window share `hud.json` and an open HUD applies changes immediately

**Notes**
- Toolbox and bridge plugin both `1.3.0-beta5`; bridge has no interface change, version sync only

## [1.3.0-beta4] - 2026-12-15

修 beta3 悬浮窗的会话下拉（顶部那一行）显示成一条白底浅字的空条：WPF 默认 ComboBox 的框体是浅色的，浅色文字看不见。

### 中文

**修复**
- 会话下拉改为浅底深字（白底 `#FFFFFF`、文字 `#111827`、灰边），选中会话的标题可见；下拉项保持白底深色
- 其他不变（beta3 的会话切换 / 通知开关 / 状态胶囊 / 左侧滚动 / 插件卡片 logo 与双语）

**说明**
- 工具箱与桥接插件版本号一致：`1.3.0-beta4`
- 只改了 HUD 的控件配色

### English

Fixes the beta3 HUD conversation dropdown rendering as a blank white strip with nearly invisible light text: WPF's default ComboBox box is light.

**Fixed**
- The dropdown now uses dark text on a white box (`#FFFFFF` background, `#111827` text, grey border) so the selected conversation title is visible

**Notes**
- Toolbox and bridge plugin both `1.3.0-beta4`
- Colour-only change in the HUD

## [1.3.0-beta3] - 2026-12-15

悬浮窗可用性更新：会话切换、通知开关、主窗口状态胶囊、左侧滚动；桥接插件卡片补 logo 和双语说明。

### 中文

**新增**
- HUD 顶部会话下拉：列出最近 20 个会话（标题 + 修改时间）；切换后从日志回填最近 8 条 user/assistant 文字消息，Enter 发送到所选会话；不手动选择时仍跟随流式事件自动切换
- HUD 头部「通知：开 / 关」开关（写 `hud.json`）：关闭后桥接插件不再接管 `approval/request`，DSH 桌面弹窗照常；任务完成气泡也不弹；桥接插件新增 `POST /config`
- 主窗口右上角桥接状态胶囊：**运行中（绿）/ 未运行（红）/ 未安装（灰）**，每 2 秒用 `/health` 只读探测（不把工具箱登记为在线客户端），安装状态看 profile 的 bundles
- 桥接插件卡片：`package.json` 加 `"icon": "./icon.png"` 与中英双语 description，插件列表显示 logo
- `SessionRepairService.ReadRecentMessages`：从会话日志读最近的 user/assistant 文本（跳过 system-reminder / 时间戳消息）

**改进**
- 主窗口左侧导航放进 `ScrollViewer`，窗口矮时底部信息不再被裁掉

**移除**
- 左侧「桥接插件：安装/卸载」按钮：卸载改到 DSH 插件详情页的「卸载」，状态由右上角胶囊展示

**说明**
- 工具箱与桥接插件版本一致：`1.3.0-beta3`；这是本地测试版
- 授权提示仍是置顶确认条 + 托盘气泡，不是 Windows 系统通知按钮
- 悬浮窗文案暂为中文

### English

Usability update for the HUD: session switching, a notifications toggle, a bridge status capsule, and a scrollable sidebar; the bridge plugin card gets a logo and bilingual description.

**Added**
- Session dropdown at the top of the HUD: the 20 most recent conversations (title + time). Switching reads the last 8 user/assistant text messages from the log; Enter sends to the selected session. Without a manual choice the HUD still follows streaming events
- "通知：开/关" toggle in the HUD header (saved in `hud.json`): when off the bridge stops claiming `approval/request` (new `POST /config`) so the DSH desktop prompt answers, and completion balloons are suppressed
- Bridge status capsule at the top-right of the main window: running (green) / not running (red) / not installed (grey), probed every 2 s via `/health` (read-only, does not register the toolbox as an online client); install state comes from the profile bundles
- Bridge plugin card: `"icon": "./icon.png"` and a bilingual description
- `SessionRepairService.ReadRecentMessages` reads recent user/assistant text (skips system-reminder and clock lines)

**Changed**
- The left navigation sits inside a `ScrollViewer`, so bottom entries are no longer clipped on short windows

**Removed**
- The "桥接插件：安装/卸载" sidebar button (uninstall from the DSH plugin detail page; status is shown by the capsule)

**Notes**
- Toolbox and bridge plugin version stay aligned: `1.3.0-beta3`; local test build
- Approval prompts remain a topmost confirmation card plus a tray balloon, not native Windows toast buttons
- HUD labels are Chinese-only for now

## [1.3.0-beta2] - 2026-12-14

修 beta1 安装桥接插件把 profile 的 `package.json` 写成 **UTF-8 BOM**，导致 DSH 重启时 `JSON.parse` 失败（`SyntaxError: Unexpected token '﻿'`）、插件也进不了列表的问题。

### 中文

**修复**
- `bridge/install.ps1`、`uninstall.ps1` 改为用 `UTF8Encoding($false)` 写 `package.json`（无 BOM），写之前用 `JSON.parse` 验证，失败自动还原备份
- 工具箱新增内置「桥接插件：安装/卸载」按钮（`BridgeInstaller.cs`），不再依赖 PowerShell：复制到 `%LOCALAPPDATA%\dsh-toolbox\bridge`、建 junction、改 `package.json` 为无 BOM 的 UTF-8 并校验后再覆盖
- 安装/卸载前读入时会剥掉旧文件可能带的 BOM

**说明**
- beta1 的启动报错根因是 install.ps1 在 Windows PowerShell 5.1 下 `Set-Content -Encoding UTF8` 加了 BOM；DSH 读取 profile `package.json` 用的是 `JSON.parse`
- 已装过 beta1 的机器：先在工具箱点「桥接插件：安装/卸载」选中已安装项卸载，再安装一次；或直接运行新的 install.ps1
- 桥接插件版本号与工具箱一致：`1.3.0-beta2`

### English

Fixes the beta1 bridge installer writing the profile `package.json` as **UTF-8 with BOM**, which made DSH's `JSON.parse` fail on restart and kept the plugin out of the list.

**Fixed**
- `bridge/install.ps1` and `uninstall.ps1` now write with `UTF8Encoding($false)`, verify with `JSON.parse`, and restore the backup on failure
- Built-in "桥接插件：安装/卸载" button in the toolbox (`BridgeInstaller.cs`) no longer depends on PowerShell: copies to `%LOCALAPPDATA%\dsh-toolbox\bridge`, creates the junction, edits `package.json` without a BOM and verifies before replacing
- Existing BOMs are stripped on read

**Notes**
- Root cause: under Windows PowerShell 5.1 `Set-Content -Encoding UTF8` writes a BOM
- If beta1 was installed: use the toolbox button to uninstall then install again, or re-run the fixed install.ps1
- Plugin version stays in lockstep: `1.3.0-beta2`

## [1.3.0-beta1] - 2026-12-14

更名 **DSH 工具箱 / DSH Toolbox**，第一个 1.3.0 测试版：悬浮窗 HUD + 桥接插件 + 授权/完成提示。

### 中文

**新增**
- 悬浮窗 HUD：半透明置顶小窗，实时显示当前会话的 assistant 文本流与最近对话；一行输入框经桥接插件发送到 DSH 当前会话
- 桥接插件 `dsh-toolbox-bridge` **1.3.0-beta1**（与工具箱版本号一致）：只绑定 127.0.0.1 的本地 HTTP 服务 + 一次性令牌，推送文本增量 / turn end / 授权请求，接收发送与授权结果
- 授权确认条：桥接插件接管 `approval/request` 后推给工具箱，可点「允许 / 拒绝 / 打开 DSH」；12 秒无人处理、请求被取消或工具箱掉线时自动 `next()` 交回 DSH 桌面弹窗，绝不自动允许
- 任务完成：`assistant-stream` 的 `end` 帧触发托盘气泡提示，点击气泡切回 DSH
- 全局热键 `Ctrl+Alt+H` 显示/隐藏悬浮窗；托盘菜单切换点击穿透；记忆位置、透明度、字号
- 主窗口左侧新增「悬浮窗 HUD」按钮；也可用 `--hud` 启动参数直接打开悬浮窗
- 桥接插件安装/卸载脚本：`bridge/install.ps1`、`bridge/uninstall.ps1`（会先备份 profile 的 package.json）
- 更名：标题、品牌、页脚改为 DSH 工具箱 / DSH Toolbox（仓库名暂不改）

**说明**
- 1.3.0-beta1 是测试版，只做本地测试包
- 授权提示目前是置顶确认条 + 托盘气泡，不是 Windows 系统通知按钮
- 悬浮窗文案暂为中文

### English

Renamed to **DSH 工具箱 / DSH Toolbox**. First 1.3.0 beta: floating HUD, host bridge plugin, approval and completion prompts.

**Added**
- HUD: a translucent always-on-top window showing the live assistant text stream and recent messages; the one-line input sends through the bridge into the current DSH session
- Bridge plugin `dsh-toolbox-bridge` 1.3.0-beta1 (same version as the toolbox): loopback-only HTTP with a one-time token, pushes text deltas / turn end / approval requests, accepts sends and approval outcomes
- Approval card: the bridge claims `approval/request` only while a toolbox client has polled recently and leases the decision for 12 seconds; no answer, abort or a missing toolbox delegates with `next()` to the DSH desktop prompt — never auto-allowed
- Completion balloon when the assistant stream ends; clicking returns to DSH
- Global hotkey Ctrl+Alt+H, tray menu with click-through toggle, remembered position / opacity / font size
- "悬浮窗 HUD" button in the main window; `--hud` starts the HUD directly
- Bridge install/uninstall scripts with a package.json backup

**Notes**
- 1.3.0-beta1 is a local test build
- Approval prompts use an always-on-top card plus a tray balloon, not native Windows toast buttons yet
- HUD labels are Chinese-only for now

## [1.2.0] - 2026-12-14

对比上一正式版 1.1.0：修复工具新增「会话打不开 / 对话消失 / 顺序错乱」的检查、修复与从备份恢复；适配 DSH 0.3.0-rc.1 的目录、版本校验与诊断口径。

### 中文

**新增**
- 修复工具新增会话日志检查与修复：识别 seq 断号、重复、整体偏移，投递记录错误，引用序号越界，以及 `developer/message` 的 turn/step 非法
- 会话列表显示标题、修改时间、大小和短 ID，支持按标题、工作区或会话 ID 搜索，滚动与中文标题正常
- 修复前自动备份 `.bak-时间`，修复后按 DSH 的 V4 规则复验；失败不会覆盖原日志
- 同一页可从任意 `.bak-时间` 备份一键恢复；恢复前把当前日志另存为新的备份，恢复本身也可以撤回
- 备份新增 DSH 0.3.0 的 `settings.json`、桌面设置 `desktop\settings.json`、插件操作日志 `plugin-operations\operations.jsonl`，以及 `ai-analyze`、`dsh-ai-cut` 插件数据
- 诊断新增 DSH 版本比对、桌面设置是否存在、认证 Cookie 库大小、插件操作失败统计与最近失败时间

**改进**
- 版本校验系列改为 `0.3.0`；更新的系列显示「版本较新（未验证）」并放行，不再误报「版本不匹配」禁用重装
- Web 端 CLI 定位兼容 asar 与解包布局；注册表没有记录时，从运行中的 `DeepSeek Harness.exe` 反查安装路径
- zstd 帧改为按帧结构遍历，不再在压缩数据里搜索魔数；重写时带校验和，与 DSH 自身写法一致
- seq 重编号改为从 0 连续编号、会话头不写 seq，并同步重映射 `throughSeq`、`messageSeqs`、`headerSeq` 和压缩区间

**修复**
- 修复测试版修复工具把日志写坏（seq 整体 +2、`throughSeq` 写成总条数）导致会话从列表消失的问题

**说明**
- 修复会重写 `seq` 与投递记录，属破坏性操作；建议先退出 DSH，并保留自动备份
- 日志末尾有中断的 zstd 帧时会拒绝修复：先让 DSH 打开一次该会话完成尾部恢复
- 仍不处理磁盘损坏、凭据、插件依赖或 DSH 进程问题

### English

Compared to the previous stable 1.1.0: Repair Tools gains conversation-log inspection, repair, and restore-from-backup for "conversation won't open / disappeared / out of order", plus DSH 0.3.0-rc.1 directories, version gate, and diagnostics.

**Added**
- Conversation-log repair detects seq gaps, duplicates and offsets, delivery-marker errors, out-of-range seq references, and invalid `developer/message` turn/step
- Conversation list shows title, modified time, size and short id, with search by title, workspace or id, working scrolling and Chinese titles
- A `.bak-<time>` copy is written before repair and the result is re-validated with DSH's V4 rules; a failed repair never overwrites the log
- Restore from any `.bak-<time>` copy on the same page; the current log is saved as another backup first, so a restore can be undone
- Backups now include DSH 0.3.0 `settings.json`, desktop `settings.json`, the plugin operation journal, and `ai-analyze` / `dsh-ai-cut` plugin data
- Diagnostics report the DSH version, desktop settings presence, auth-cookie store size, and plugin-operation failures with the latest failure time

**Changed**
- The verified series is `0.3.0`; a newer series runs as "newer, unverified" instead of blocking reinstall
- The Web CLI is located in both asar and unpacked layouts; without a registry entry the install path comes from a running `DeepSeek Harness.exe`
- zstd frames are walked structurally instead of searching for magic bytes; rewritten frames carry a checksum like DSH's own writer
- Seq is renumbered densely from 0 with no seq on the header, and `throughSeq`, `messageSeqs`, `headerSeq` and compaction ranges are remapped

**Fixed**
- The test-build repair wrote invalid logs (seq shifted by two, `throughSeq` set to the event count), which made DSH reject the conversation and drop it from the list

**Notes**
- Repair rewrites `seq` and delivery markers, so it is destructive: quit DSH first and keep the automatic backup
- A torn zstd frame at the end refuses repair; let DSH open the conversation once to recover the tail
- Disk damage, credentials, plugin dependencies, and DSH process problems remain out of scope


## [1.1.0] - 2026-12-06

对比上一正式版 1.0.1：在 WPF 原生界面上加入全量备份与恢复，支持配置/标准/完整/仓鼠/自定义五档，并修复备份历史按钮裁切。

### 中文

**新增**
- 全量备份五档：配置快照、标准全量、完整全量、仓鼠模式、自定义
- 配置快照包含 profile 配置与 DSH 全局设置；标准全量再加入会话、附件、插件数据和工作区索引
- 完整全量支持 `link:` 插件源码和已登记工作区；仓鼠模式可包含 `node_modules`、浏览器 engine、runtime、缓存和日志
- 自定义模式支持逐项勾选、选择工作区和排除 glob
- 备份历史显示时间、档位、体积和文件数，支持打开目录与从清单恢复
- 恢复前自动为配置/设置生成安全副本
- 保留原有 `package.json` 备份列表与恢复入口

**改进**
- 默认备份目录改为 `%LOCALAPPDATA%\dsh-external-tools\full-backups`
- 备份前提供体积、文件数和剩余空间估算；备份/恢复后台执行并可取消
- 备份清单记录档位、来源、排除规则、文件数和警告

**修复**
- 修复备份历史行「打开」按钮左半边被固定列宽裁切

**说明**
- 不备份 `.credentials.yaml`；恢复按原始路径写回，暂不支持工作区重映射

### English

Compared to the previous stable 1.0.1: adds full backup and restore on the native WPF UI with Config, Standard, Full, Hamster, and Custom tiers, and fixes the clipped button in backup history.

**Added**
- Five backup tiers: Config snapshot, Standard, Full, Hamster, Custom
- Config snapshot includes profile configuration and DSH global settings; Standard adds sessions, attachments, plugin data, and workspace index
- Full includes `link:` plugin sources and registered workspaces; Hamster can include `node_modules`, browser engine, runtime, caches, and logs
- Custom mode supports per-block selection, workspace selection, and exclude globs
- Backup history shows time, tier, size, and file count, with open-folder and restore-from-manifest actions
- Automatic safety copy of configuration/settings before restore
- Preserves the existing `package.json` backup list and restore entry

**Changed**
- Default backup root is now `%LOCALAPPDATA%\dsh-external-tools\full-backups`
- Size, file-count, and free-space estimates before backup; backup/restore run in the background and can be cancelled
- Manifests record tier, sources, exclude rules, file counts, and warnings

**Fixed**
- The left half of the "Open" button in backup history was clipped by a fixed-width column

**Notes**
- `.credentials.yaml` is not backed up; restore writes to original paths and does not remap workspaces yet

## [1.0.1] - 2026-11-29

对比上一正式版 1.0.0：界面层改为 WPF 原生，内核和文件操作不变；模块入口补齐，并修复插件识别与窄窗口裁切。

### 中文

**新增**
- 主界面和全部模块页改为 WPF，不再用 `WindowsFormsHost` 承载模块
- 插件页使用四列 DataGrid：状态 / 插件 / 版本 / 备注；支持多选批量启停、详情与 README、打开插件目录、npm 更新、筛选
- 恢复“DSH 运行时强制写入”和 profile / DSH 状态
- 安全模式显示当前状态，进入/退出按钮与文案联动
- 备份页增加刷新、打开备份目录和保留数量提示
- Web 端增加版本状态、端口说明和运行中确认
- 诊断增加 DSH 路径、版本、验证状态和 ERROR/WARN 建议
- 日志增加复制日志和可双击查看的分析结果
- 重装增加版本保护、安装包校验、运行中确认、重新检测和打开安装目录
- 关于保留原内容，补充项目、作者、MIT、WPF/.NET 与第三方声明

**改进**
- 模块标题、描述、按钮和页面状态跟随中文 / English / 跟随系统切换
- 插件、日志、诊断工具栏改为可换行；表格列增加最小宽度、横向滚动和完整文本 tooltip
- 空状态、筛选计数和操作提示补齐

**修复**
- 修复 bundle 数组兼容问题，插件启用状态不再全部误判为禁用
- 修复插件页窄窗口下工具栏被裁、版本/备注截断
- 修复日志/诊断页工具栏按钮不可见
- 删除已失效的“本工具插件”自身启用区块

### English

Compared to the previous stable 1.0.0: the UI layer is now native WPF with the same kernel and file operations; module actions are restored, and plugin detection plus narrow-window clipping are fixed.

**Added**
- The shell and every module page are now WPF; modules are no longer hosted through `WindowsFormsHost`
- Plugin page with a four-column DataGrid (status / plugin / version / notes), multi-select batch enable/disable, details and README, open package folder, npm update and filtering
- Restored "force write while DSH runs" and profile / DSH status
- Safe mode shows its current state with matching enter/exit labels
- Backup page adds refresh, open backup folder and retention hint
- Web adds version state, port note and running confirmation
- Diagnosis adds DSH path, version, verification state and ERROR/WARN advice
- Logs add copy and double-clickable analysis findings
- Reinstall adds version guard, installer validation, running confirmation, re-check and open install folder
- About keeps the original content and adds project, author, MIT, WPF/.NET and third-party notices

**Changed**
- Module titles, descriptions, buttons and states follow Chinese / English / Follow system
- Plugin, log and diagnosis toolbars wrap; table columns get minimum widths, horizontal scrolling and full-text tooltips
- Empty states, filter counts and action hints are restored

**Fixed**
- Bundle-array compatibility: plugin enabled states are no longer all reported as disabled
- Clipped plugin toolbar and truncated version/notes at narrow widths
- Hidden log/diagnosis toolbar actions
- Removed the obsolete self-plugin enable/disable block
## [1.0.0] - 2026-11-24

首个正式版。这里只写它能做什么，不写迭代过程。

### 中文

**独立便携**
- 单个 Windows EXE，双击运行；不需要安装器、服务、后台进程，不加载 DSH / Node / Electron。
- EXE 可以单独复制、压缩、发给别人；不依赖 DSH 插件，也不注册 DSH 设置页。
- 使用 `highestAvailable` manifest：管理员账号启动会走 UAC，标准账号仍可运行。
- 需要 Windows 10 / 11 和 .NET Framework 4.x；不需要 .NET SDK、Node、pnpm 或 DSH 运行时。

**启动与定位**
- 优先读取 `DSH_NODE_EXECUTABLE`，其次读取 HKCU 卸载项和常见安装路径，定位当前 DSH。
- 读取 DSH EXE 的文件版本，按 `0.2.2` 系列校验；版本不匹配时禁用重装入口，避免把不兼容的安装包覆盖上去。
- 自动定位 profile、`package.json`、`cordis.patch.yml`、CLI `lib/bin.js` 和 Web profile；也允许手动选择 profile。

**一键诊断**
- 检查 `package.json` 是否可解析、`dsh.profile.bundles` 是否完整、依赖目录是否存在。
- 检查 `cordis.patch.yml`、bundle 版本、DSH 进程、端口占用、配置备份和最近日志。
- 输出可复制的中文 / English 诊断报告，给出 `[OK]`、`[INFO]`、`[WARN]`、`[ERROR]` 分级结果。
- 支持导出诊断 ZIP：包含配置、patch、日志、bundle 列表、进程列表和诊断报告，便于发给别人排查。

**安全模式**
- 只保留 `dsh-base` / `dsh-web-app`，把其它 bundle 临时移出启动列表，用来判断 DSH 是否被某个插件拖垮。
- 写入前自动备份 `package.json`；退出安全模式时恢复原来的 bundle 列表。
- 安全模式记录写在 profile 下，DSH 重启后仍可识别和退出。

**备份恢复**
- 每次修改配置前自动备份 `package.json`，滚动保留最近备份。
- 列表显示备份时间、文件大小；恢复前再次备份当前配置，避免“恢复一次把当前状态也弄丢”。
- 也可以直接从“备份恢复”模块打开备份目录。

**日志分析**
- 离线规则匹配 DSH 日志，识别端口占用、依赖缺失、模块解析失败、插件加载异常、进程崩溃等常见问题。
- 汇总问题级别、出现次数、相关日志文件和可执行建议。
- 纯本地分析，不上传日志、配置或任何诊断数据。

**进程处理**
- 查看当前 DSH 进程数量和 PID。
- 结束卡死或残留的 DSH 进程；也可以直接启动 DSH。
- 进程操作前提示影响范围，避免误杀其它程序。

**依赖与配置修复**
- 在 profile 目录执行 `pnpm install --prefer-offline`，修复 `node_modules` 缺失或依赖损坏。
- 备份后重置损坏的 `cordis.patch.yml` 为 `[]`，不删除任何 bundle。
- 一键打开配置目录、工具目录、日志目录和 README，方便手工排查。

**插件控制**
- 列出 profile 中的全部 bundle，显示插件名称、包名、版本、启用状态和安装来源。
- 名称优先读取 `displayName` / `title` / README，未知时回退包名；悬停可看包名和说明。
- 支持启用 / 禁用插件；受保护的核心插件不能禁用；写入前备份、写入后校验。
- 支持查看插件详情：名称、包名、版本、状态、类型、安装路径、依赖声明、作者、许可、仓库、描述和 README 摘要。
- 支持通过 npm registry 更新第三方插件，命令为 `npm install <包名>@latest --save --no-audit --no-fund --package-lock=false`；更新前备份 `package.json`，更新后提示重启 DSH。
- 本地 `link:` / `file:` 插件和官方内置 bundle 会明确提示不走 npm 更新，避免误操作。

**Web 端 DSH**
- 使用 DSH 自带 CLI 的绝对路径启动独立的 web profile，不依赖 `dsh` PATH 或 `DSH_*` 环境变量。
- 显示 profile、CLI 路径和启动 URL；Web profile 与 desktop 的插件、设置、会话隔离。
- 启动过程写到临时 `.cmd`，在可见终端里运行，方便看到 CLI 输出和端口。

**重装入口**
- 自动搜索官方安装包并显示路径；也允许手动选择安装包。
- 按当前 DSH 版本校验，版本不匹配时禁用安装入口。
- 只打开官方安装包做覆盖安装，不自动卸载、不删除 profile。

**语言与界面**
- 简体中文 / English 双语；默认跟随系统，非中文 / 英文系统回退中文。
- 切换语言原地重建界面，不重启 EXE；保留当前模块和“运行时强制写入”勾选。
- Windows 11 设置 / Office 风格：浅灰底、白色卡片、细边框、线性图标，只保留一个蓝色强调色。
- 首页 3 列 / 2 列响应式布局；1060×720 和 920×620 都检查过，不横向裁切。
- 卡片描述和提示按字号计算行距，标题按字号保留最小高度；长文本换行 + tooltip，避免截断。
- 图标为 DeepSeek 鲸鱼 + 右下角齿轮；提供 16 / 24 / 32 / 48 / 64 / 128 / 256 多尺寸 ICO。

**安全设计**
- 配置写入统一走“备份 → 写入 → 回读校验”，失败时保留备份路径。
- 受保护插件列表固定，禁止误禁用 `dsh-base` / `dsh-web-app` 等核心 bundle。
- 不注册 Agent 工具，避免模型获得“关掉任意插件”的能力。
- 日志分析离线；Web 启动只调用本机 DSH CLI；不下载安装包。

**测试**
- 自检覆盖：配置往返读取、写入 / 禁用 / 启用、安全模式进入 / 退出、patch 重置。
- 发布验证：profile 复制后执行自检，`roundTrip`、`writeTest`、`safeModeTest`、`patchTest` 全部为 `true`。
- 界面验证：首页、插件控制、关于、安全模式、备份恢复、诊断、日志、Web、重装、修复工具逐页检查；中文 / English 均验证。
- 构建验证：使用 Windows 自带 `csc.exe`，不依赖 .NET SDK、Node 或 pnpm。

### English

**Standalone**
- One Windows EXE, double-click to run; no installer, service, or background process, and no DSH / Node / Electron runtime.
- The EXE can be copied, zipped, or shared on its own; it does not depend on a DSH plugin and registers no DSH settings page.
- Uses a `highestAvailable` manifest: administrators get a UAC prompt, standard users can still run it.
- Requires Windows 10 / 11 and .NET Framework 4.x; no .NET SDK, Node, pnpm, or DSH runtime is required.

**Discovery**
- Finds the current DSH through `DSH_NODE_EXECUTABLE`, the HKCU uninstall entry, and common install paths.
- Reads the DSH EXE file version and validates the `0.2.2` series; a mismatch disables reinstall to avoid overwriting with an incompatible build.
- Resolves the profile, `package.json`, `cordis.patch.yml`, CLI `lib/bin.js`, and web profile; manual profile selection is also supported.

**One-click diagnosis**
- Checks whether `package.json` parses, whether `dsh.profile.bundles` is complete, and whether dependency folders exist.
- Checks `cordis.patch.yml`, bundle versions, DSH processes, port conflicts, config backups, and recent logs.
- Produces a copyable Chinese / English report with `[OK]`, `[INFO]`, `[WARN]`, and `[ERROR]` levels.
- Exports a diagnostic ZIP with config, patch, logs, bundle list, process list, and report for sharing.

**Safe mode**
- Keeps only `dsh-base` / `dsh-web-app` and temporarily removes other bundles to isolate a plugin-caused startup failure.
- Backs up `package.json` before writing; exiting safe mode restores the previous bundle list.
- The safe-mode record lives under the profile and survives DSH restarts.

**Backup and restore**
- Automatically backs up `package.json` before every config write and keeps recent rotations.
- Shows backup time and size; backs up the current config again before restoring, so a restore cannot lose the current state.
- Opens the backup folder directly from the Backup and restore module.

**Log analysis**
- Offline rule matching for port conflicts, missing dependencies, module resolution failures, plugin load errors, and crashes.
- Summarizes severity, count, source log file, and a practical suggestion.
- Purely local: no logs, config, or diagnostic data are uploaded.

**Process control**
- Shows the current DSH process count and PIDs.
- Kills a hung or leftover DSH process; can also start DSH.
- Explains the impact before acting to avoid killing unrelated programs.

**Dependency and config repair**
- Runs `pnpm install --prefer-offline` in the profile to repair missing `node_modules` or broken dependencies.
- Backs up and resets a broken `cordis.patch.yml` to `[]` without deleting any bundle.
- Opens the config, tool, log, and README locations for manual repair.

**Plugin control**
- Lists every bundle in the profile with display name, package id, version, enabled state, and install source.
- Resolves display names from `displayName` / `title` / README and falls back to the package id; hover shows the package id and description.
- Enables or disables plugins; protected core plugins cannot be disabled; writes are backed up and verified.
- Shows plugin details: name, package, version, status, type, install path, dependency spec, author, license, repository, description, and README excerpt.
- Updates third-party plugins through the npm registry with `npm install <package>@latest --save --no-audit --no-fund --package-lock=false`; backs up `package.json` first and asks for a DSH restart afterward.
- Explains that local `link:` / `file:` plugins and official built-in bundles do not use the npm update path.

**Web DSH**
- Starts an isolated web profile through the DSH CLI's absolute path, without relying on a `dsh` PATH entry or `DSH_*` environment variables.
- Shows the profile, CLI path, and startup URL; the web profile keeps its plugins, settings, and sessions separate from desktop.
- Writes a temporary `.cmd` and runs it in a visible terminal so CLI output and port selection remain visible.

**Reinstall entry**
- Finds the official installer and shows its path; manual selection is also supported.
- Validates the current DSH version and disables installation on a mismatch.
- Only opens the official installer for an in-place install; it never auto-uninstalls or deletes the profile.

**Language and UI**
- Simplified Chinese / English UI; follows the system language by default and falls back to Chinese for other locales.
- Rebuilds the UI in place when switching languages; keeps the current module and the force-write checkbox.
- Windows 11 Settings / Office-inspired visual: light gray surface, white cards, thin borders, line icons, and a single blue accent.
- Responsive 3-column / 2-column home layout; checked at 1060×720 and 920×620 without horizontal clipping.
- Line spacing follows font size; titles keep a minimum height; long text wraps and exposes a tooltip instead of being cut off.
- Icon: DeepSeek whale plus a lower-right gear, with 16 / 24 / 32 / 48 / 64 / 128 / 256 ICO sizes.

**Safety**
- Every config write follows backup → write → read-back verification; a failure preserves the backup path.
- Protected core plugins cannot be disabled by mistake.
- No Agent tools are registered, so a model cannot disable arbitrary plugins.
- Log analysis is offline; web startup only invokes the local DSH CLI; no installer is downloaded.

**Testing**
- Self-test covers config round-trip, write / disable / enable, safe-mode enter / exit, and patch reset.
- Release check runs against a copied profile; `roundTrip`, `writeTest`, `safeModeTest`, and `patchTest` all return `true`.
- UI pass covers home, plugin control, About, safe mode, backup restore, diagnosis, logs, web, reinstall, and repair tools in Chinese and English.
- Build pass uses the Windows-bundled `csc.exe`; no .NET SDK, Node, or pnpm is required.
