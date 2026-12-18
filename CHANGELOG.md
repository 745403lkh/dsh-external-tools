# 更新日志 / Changelog

## [1.3.1-beta14] - 2026-12-18

完成 / 授权 Toast 加上会话名。

### 中文

**新增**
- 任务完成 Toast 第一行：`任务完成 · <会话名>`；拿不到标题时回退为 `任务完成`
- 授权 Toast 第一行：`需要授权 · <会话名>`（最长 30 字），第二行：`<工具名> · <原因> · N 秒内未处理将交回 DSH 窗口`；拿不到标题时保持 `需要授权：<工具名>` 的原样式
- 会话名按事件里的 `sessionId` 从 DSH 会话目录（`sessions/<工作区>/<sessionId>/session.v4.jsonl.zstd`）用 `SessionRepairService.ReadTitle` 读取（与 HUD 会话列表同一规则：用户改名优先，其次最后标题，再次首条提问）；在后台线程解析，不卡 UI

**说明**
- 工具箱与桥接插件版本一致：`1.3.1-beta14`（桥接插件无接口改动，仅版本号同步）

### English

**Added**
- Completion toast first line: `任务完成 · <session title>` (falls back to `任务完成` when the title is unavailable)
- Approval toast first line: `需要授权 · <session title>` (max 30 chars), second line: `<tool> · <reason> · countdown`; falls back to the previous `需要授权：<tool>` when no title is found
- The title is read from the DSH sessions folder using the event's `sessionId` and `SessionRepairService.ReadTitle` (same rules as the HUD session list), resolved on a background thread

**Notes**
- `1.3.1-beta14`, bridge unchanged apart from the version bump

## [1.3.1-beta13] - 2026-12-18

DSH 里其它对话的授权 / 完成也弹通知。

### 中文

**修复**
- 桥接插件 `session/event` 监听加 `{ global: true }`：其它对话的 `turn/end`、`tool/call`、`tool/result` 也能收到（按 `sessionId:seq:type` 去重，避免与根作用域重复投递）
- `BridgeService` 去掉「只认最近流式输出的那个会话」的过滤：任意会话 `turn/end` 且 reason 为 `completed` 都弹任务完成 Toast；授权本来就对任意会话生效
- 并发跑多个对话时不再漏完成通知

**说明**
- 工具箱与桥接插件版本一致：`1.3.1-beta13`；桥接插件有改动，需更新 store 并重启 DSH

### English

**Fixed**
- Bridge `session/event` listener now uses `{ global: true }` so other conversations' `turn/end` / tool events arrive (deduped by `sessionId:seq:type`)
- `BridgeService` no longer filters completion toasts to the last streaming session: any session's `turn/end` with reason `completed` notifies (approvals were already session-agnostic)
- Concurrent conversations no longer miss completion notifications

**Notes**
- `1.3.1-beta13`; the bridge changed — sync the store plugin and restart DSH

## [1.3.1-beta12] - 2026-12-18

桥接连接提升到应用级（悬浮窗关了也能通知/授权）；悬浮窗卡片拆成「打开悬浮窗」+「设置」。

### 中文

**改动**
- 新增应用级 `BridgeService`：只要工具箱进程还在（主窗口开着或缩在托盘），就一直轮询桥接插件；不再依赖悬浮窗窗口存在
  - 任务完成 Toast、授权 Toast（允许 / 拒绝）与 `/approval` 回传都由应用级处理；通知开关（`hud.json` 的 `Notify`）为关时不弹 Toast、不接管授权
  - 悬浮窗只负责显示；关闭悬浮窗不会停掉桥接连接
  - `HudPrefs` 一保存就同步通知开关到桥接插件
- 总览的「悬浮窗 HUD」卡片拆成两块：
  - **左区**（标题/说明）点击 → 直接打开悬浮窗（桥接未运行时照旧提示）
  - **右区**（齿轮 + 设置）→ 打开悬浮窗设置页
- 左侧导航「悬浮窗 HUD」仍进入设置页

**说明**
- 工具箱与桥接插件版本一致：`1.3.1-beta12`（桥接插件无接口变化）

### English

**Changed**
- New app-level `BridgeService`: polls the bridge whenever the toolbox process runs (window open or in the tray), independent of the HUD window
  - Completion toasts and approval toasts + `/approval` replies are handled app-wide; the notifications switch in `hud.json` still gates them
  - Closing the HUD no longer stops the bridge connection; HUD is display-only for these events
  - Saving `HudPrefs` syncs the notifications switch to the bridge
- The overview "悬浮窗 HUD" card is split: left area opens the HUD directly, the right gear/设置 button opens the HUD settings page
- The sidebar "悬浮窗 HUD" nav still opens the settings page

**Notes**
- `1.3.1-beta12`

## [1.3.1-beta11] - 2026-12-18

修复点了 Toast 的「允许 / 拒绝」没有回传结果。

### 中文

**修复**
- `notify.log` 显示 Toast 已显示、点击也已到达：`toast activated arg=action=allow;id=…` —— 但参数用**分号**分隔，旧解析只按 `&` 拆分，认不出 `allow`，于是当作普通点击只激活 DSH，没调 `/approval`，12 秒后 delegated
- `OnToastActivated` 现在同时接受 `&` 和 `;` 分隔符；点击「允许 / 拒绝」会回传 `allowed-once` / `rejected`

**说明**
- 工具箱与桥接插件版本一致：`1.3.1-beta11`（桥接插件无接口变化）

### English

**Fixed**
- `notify.log` showed the toast click arrived as `action=allow;id=…` — semicolon separated while the parser split only on `&`, so the allow was not recognised and `/approval` was never called
- `OnToastActivated` now accepts both `&` and `;`; 允许 / 拒绝 map to allowed-once / rejected

**Notes**
- `1.3.1-beta11`

## [1.3.1-beta10] - 2026-12-17

修复授权 Toast 不显示：文本行数超过 Toast 上限。

### 中文

**修复**
- beta9 的 `notify.log` 定位：`ShowApproval` 抛出 `We have reached max lines allowed (4) per toast` —— 授权 Toast 用了 4 条 `AddText`（标题、工具名、原因、倒计时），异常被吞，Toast 没发出去，12 秒后 delegated
- 把授权 Toast 的文本合并成 2 行：`需要授权：<工具>`，第二行 `原因 · N 秒内未处理将交回 DSH 窗口`
- 保留 `notify.log` / `bridge.log` 诊断日志

**说明**
- 工具箱与桥接插件版本一致：`1.3.1-beta10`（桥接插件无接口变化）

### English

**Fixed**
- `notify.log` showed `ShowApproval` throwing `We have reached max lines allowed (4) per toast`; the approval toast used 4 AddText lines, the exception was swallowed and no toast appeared
- Merged the approval toast text into 2 lines (`需要授权：<tool>` and `reason · countdown`)
- Kept the notify.log / bridge.log diagnostics

**Notes**
- `1.3.1-beta10`

## [1.3.1-beta9] - 2026-12-17

授权 Toast 没显示 —— 加诊断日志定位。

### 中文

**诊断**
- 实测：桥接插件认领了 `approval` 事件，12 秒无应答后 `approval-ended`（delegated）交回 DSH —— 认领/轮询正常，问题在 HUD 收到事件后的 Toast 显示环节
- HUD 写 `%LOCALAPPDATA%\dsh-toolbox\notify.log`：收到 approval 事件、notifyEnabled、ShowApproval 调用与异常、Toast 激活参数、初始化
- 桥接插件写 `%LOCALAPPDATA%\dsh-toolbox\bridge.log`：approval 是否认领、clientAge、通知开关、租约超时/结果
- 其他无变化

**说明**
- 工具箱与桥接插件版本一致：`1.3.1-beta9`；需要重启 DSH（桥接插件带日志）

### English

**Diagnostics**
- Verified the bridge claims the approval event and delegates after 12 s — the gap is the HUD-side toast display
- HUD writes `notify.log`; bridge writes `bridge.log` (claim decision, clientAge, lease outcome)
- `1.3.1-beta9`; restart DSH so the bridge with logging is loaded

## [1.3.1-beta8] - 2026-12-16

授权请求也改用 Windows 原生 Toast（带「允许 / 拒绝」按钮）。

### 中文

**改动**
- 授权请求到来时不再弹自绘的 `ApprovalPopup` 确认条（该类已删除），改发 **Windows 原生 Toast**：
  - 「需要授权」+ 工具名 + 原因（截断）+ 剩余秒数
  - 按钮 **「允许」→ allowed-once**、**「拒绝」→ rejected**；Toast 带 tag/group，处理完自动撤下
  - 点按钮 → `ToastNotificationManagerCompat.OnActivated` → `NativeNotifications.ApprovalChoice` → HUD 调桥接 `/approval` 回传；点正文 → 回到 DSH 窗口
  - `approval-ended`（含超时 delegated）→ 撤下该 Toast
- HUD 状态栏显示「需要授权：<工具>（见系统通知）」；超时 12 秒仍自动交回 DSH 桌面弹窗
- 通知开关 / 桥接逻辑不变

**说明**
- 工具箱与桥接插件版本一致：`1.3.1-beta8`（桥接插件无接口变化）

### English

**Changed**
- Approvals now use a native Windows Toast with 允许 / 拒绝 buttons instead of the custom `ApprovalPopup` window (deleted):
  - "需要授权" + tool name + reason + seconds left; buttons map to allowed-once / rejected; toast has tag/group and is removed on approval-ended
  - Button clicks arrive via `ToastNotificationManagerCompat.OnActivated` → `NativeNotifications.ApprovalChoice` → HUD posts `/approval`; body click focuses DSH
  - The 12 s lease fallback to DSH's desktop dialog is unchanged

**Notes**
- `1.3.1-beta8`

## [1.3.1-beta7] - 2026-12-16

通知改回 Windows 原生（WinRT Toast + 自定义图标）；× 最小化到托盘，新增「退出」按钮。

### 中文

**通知**
- 任务完成 / 点击穿透提示改用 **Windows 原生 Toast**（`CommunityToolkit.WinUI.Notifications` 7.1.2，WinRT），左侧图标用工具箱自己的 `app-256.png`（`AppLogoOverride`）
- 点击 Toast 回到 DSH 窗口；删除自制 `ToastWindow`
- 目标框架改为 `net8.0-windows10.0.19041.0`，新增 NuGet 依赖 `CommunityToolkit.WinUI.Notifications 7.1.2`（MIT）
- 设置里的文案改回「系统通知」

**托盘与退出**
- 右上角 × 现在 **最小化到托盘**（`OnClosing` 拦截 → Hide，弹一次气泡提示）；托盘图标菜单：打开主窗口 / 显示·隐藏悬浮窗 / 切换点击穿透 / 退出 DSH 工具箱，双击恢复窗口
- 左侧「设置」下面新增 **「退出」** 按钮：真正退出程序（`Application.Shutdown`）
- 托盘图标由主窗口统一管理，HUD 不再另建一个（独立 `--hud` 启动时保留自己的托盘）

**说明**
- 工具箱与桥接插件版本一致：`1.3.1-beta7`（桥接插件无接口变化）

### English

Notifications back to native Windows WinRT Toasts with the app icon; the close button minimizes to the tray and a real Exit button was added.

**Notifications**
- Completion / click-through tips use Windows native Toast (`CommunityToolkit.WinUI.Notifications` 7.1.2, WinRT) with `AppLogoOverride` pointing at the app icon; clicking focuses DSH; custom ToastWindow removed
- Target framework net8.0-windows10.0.19041.0; new NuGet dependency CommunityToolkit.WinUI.Notifications 7.1.2 (MIT)

**Tray & exit**
- The × button now minimizes to the tray (OnClosing → Hide, one balloon hint); tray menu: open main window / show-hide HUD / toggle click-through / exit; double-click restores
- New **退出** button under Settings really exits
- One shared tray icon owned by the main window (standalone --hud keeps its own)

**Notes**
- `1.3.1-beta7`

## [1.3.1-beta6] - 2026-12-16

回退 beta5 的普通权限；壁纸只保留右键入口，且空白处也能右键。

### 中文

**修复**
- `app.manifest` 改回 `highestAvailable`（撤销 beta5 的 `asInvoker`）：恢复管理员运行，启动和原有功能正常
- 删除拖图壁纸功能（`WM_DROPFILES` / 拖放注册 / `drop.log` 诊断）——管理员窗口下 Explorer 拖放会被 Windows 拦截，不再尝试
- 壁纸只保留右键入口：总览页任意位置（**空白处也可以**）右键 → 菜单「选择壁纸图片…」/「移除壁纸」
- 之前只有按钮处右键才有菜单：给总览页根 Grid 设了透明背景，空白区域也能命中并继承右键菜单

**说明**
- 以 1.3.1-beta4 为基础（beta5 的 asInvoker 作废）
- 工具箱与桥接插件版本一致：`1.3.1-beta6`（桥接插件无接口变化）

### English

**Fixed**
- `app.manifest` back to `highestAvailable` (reverts beta5's `asInvoker`): admin launch and existing features restored
- Removed drag-image wallpaper (WM_DROPFILES / registration / drop.log diagnostics) — Explorer drag into elevated windows is blocked by Windows
- Wallpaper is right-click only: right-click anywhere on the overview page, **including empty space** → 选择壁纸图片… / 移除壁纸
- The overview root Grid got a transparent background so blank areas receive the inherited context menu

**Notes**
- Based on 1.3.1-beta4 (beta5's asInvoker is dropped); `1.3.1-beta6`

## [1.3.1-beta5] - 2026-12-16

拖图壁纸：EXE 改为普通权限启动（asInvoker），解决系统拦截拖放。

### 中文

**修复**
- `drop.log` 显示注册 API 全部成功，但窗口从未收到 `WM_DROPFILES` —— Windows 的 UIPI 在提权窗口上仍拦截了来自普通权限资源管理器的拖放
- `app.manifest` 的 `requestedExecutionLevel` 从 `highestAvailable` 改为 `asInvoker`：默认以普通权限启动，不再请求 UAC，资源管理器拖图恢复正常
- 需要管理员权限的操作由对应安装器/工具自行提权（例如重装 DSH 的安装包）
- 保留 `WM_DROPFILES` 接收、`drop.log` 诊断，以及右键「选择壁纸图片…」兜底

**注意**
- 如果你手动「以管理员身份运行」exe，拖放可能仍被 UIPI 拦；请用右键「选择壁纸图片…」，或普通方式启动

**说明**
- 工具箱与桥接插件版本一致：`1.3.1-beta5`（桥接插件无接口变化）

### English

**Fixed**
- `drop.log` showed every registration call succeeded yet the window never received `WM_DROPFILES` — UIPI still blocks drops into the elevated window
- `app.manifest` `requestedExecutionLevel` changed from `highestAvailable` to `asInvoker`: the EXE starts normally without UAC, so Explorer drag-drop works
- Admin-only steps are elevated by their own installers/tools
- Kept the `WM_DROPFILES` handler, `drop.log` and the right-click "选择壁纸图片…" fallback

**Notes**
- If you explicitly "Run as administrator", drops may still be blocked — use the right-click picker
- `1.3.1-beta5`

## [1.3.1-beta4] - 2026-12-16

拖图仍不生效：加诊断与二次注册，并加右键「选择壁纸图片…」兜底。

### 中文

**修复 / 诊断**
- 拖放注册在 `SourceInitialized` 之外，`Loaded` 后再注册一次（`DragAcceptFiles` + `ChangeWindowMessageFilterEx`），同时补上进程级的 `ChangeWindowMessageFilter`
- 写入 `%LOCALAPPDATA%\dsh-toolbox\drop.log`：注册时各项 API 返回值、收到 `WM_DROPFILES` 的次数与文件路径、异常信息
- 主页右键新增 **「选择壁纸图片…」**（文件对话框）——即使拖放被系统策略挡了也能设壁纸
- 右键菜单提示改为「也可以把图片拖到主页设为壁纸」

**说明**
- 工具箱与桥接插件版本一致：`1.3.1-beta4`（桥接插件无接口变化）

### English

Drag-drop diagnostics + second registration, plus a right-click "选择壁纸图片…" fallback.

**Changes**
- Register drop target again on `Loaded` (`DragAcceptFiles` + `ChangeWindowMessageFilterEx`) and also call the process-wide `ChangeWindowMessageFilter`
- Log to `%LOCALAPPDATA%\dsh-toolbox\drop.log`: API results, `WM_DROPFILES` hits and paths, exceptions
- Home context menu gains **选择壁纸图片…** (file picker) so wallpaper still works if drop is blocked
- Hint text updated

**Notes**
- `1.3.1-beta4`

## [1.3.1-beta3] - 2026-12-16

补回左侧入口；修复管理员窗口收不到拖图。

### 中文

**修复**
- 左侧**导航列表**新增「悬浮窗 HUD」一项（在「重装 DSH」下方，带 hud 图标），和其他工具一样有侧栏入口；总览「工具」里的卡片保留
- 左侧「设置」按钮加回（在「强制写入」开关下方；beta1 误删）
- 拖图壁纸没反应：EXE 以管理员运行（`highestAvailable`），Windows UIPI 会拦截普通权限资源管理器向提权窗口的 OLE 拖放。改用 shell 的 `WM_DROPFILES`（`DragAcceptFiles` + `ChangeWindowMessageFilterEx` 放行 `WM_DROPFILES` / `WM_COPYDATA` / `WM_COPYGLOBALDATA`）+ 窗口消息钩子，拖入图片即可设为壁纸

**说明**
- 工具箱与桥接插件版本一致：`1.3.1-beta3`（桥接插件无接口变化）

### English

**Fixed**
- Added the "悬浮窗 HUD" entry to the left navigation list (below 重装 DSH, with hud icon); the tools-grid card stays
- Added the "设置" button back to the left sidebar (below the force-write switch; accidentally removed in beta1)
- Drag-image wallpaper did nothing: the EXE runs elevated (`highestAvailable`) so UIPI blocks OLE drag-drop from a normal Explorer. Now uses the shell's `WM_DROPFILES` (`DragAcceptFiles` + `ChangeWindowMessageFilterEx` allows `WM_DROPFILES` / `WM_COPYDATA` / `WM_COPYGLOBALDATA`) with a window message hook

**Notes**
- `1.3.1-beta3`

## [1.3.1-beta2] - 2026-12-16

把「语言」和「关于」也收进「设置」，左侧栏只留导航和强制写入开关。

### 中文

**改动**
- 左侧去掉「关于」和「语言」按钮
- 「设置」窗口新增：**语言**（跟随系统 / 中文 / English，选择后立即切换界面语言）和 **关于**（按钮打开关于页，旁边显示版本号）
- 设置窗口现在包含：通知、语言、关于
- 悬浮窗 HUD 页面、壁纸彩蛋等 1.3.1-beta1 的内容不变

**说明**
- 工具箱与桥接插件版本一致：`1.3.1-beta2`（桥接插件无接口变化）

### English

"Language" and "About" moved into the Settings window; the sidebar keeps only navigation plus the force-write switch.

**Changed**
- Removed the "关于" and "语言" buttons from the sidebar
- Settings now has **语言** (system / 中文 / English, applied immediately) and **关于** (opens the About page, shows the version)
- Settings contains: notifications, language, about; HUD page and wallpaper easter egg unchanged

**Notes**
- Toolbox and bridge plugin both `1.3.1-beta2`

## [1.3.1-beta1] - 2026-12-16

整理工具箱界面：悬浮窗 HUD 与它的设置搬进总览「工具」；新增拖图设壁纸的小彩蛋。

### 中文

**改动**
- 左侧去掉「悬浮窗 HUD」按钮；总览「工具」新增一张 **悬浮窗 HUD** 卡片，点进去是悬浮窗页面
- 「悬浮窗 HUD」页：打开悬浮窗按钮 + 内容详细度、字体颜色、背景颜色、透明背景、文字深浅、透明度、字号、点击穿透、快捷键。**不含桥接状态和通知**
- 左侧「设置」只保留 **通知** 开关；桥接状态仍在右上角胶囊（未安装时提示照旧）
- 桥接插件同步版本号 `1.3.1-beta1`（无接口变化）

**小彩蛋**
- 把图片（png / jpg / bmp / gif / tif）拖到工具箱主页 → 变成主页壁纸（复制到 `%LOCALAPPDATA%\dsh-toolbox\wallpaper.*`，重启保留）
- 主页右键「移除壁纸」；壁纸带半透明遮罩，标题和卡片仍可读

### English

Toolbox layout cleanup: the HUD and its settings move into the overview "工具" cards; plus a drag-an-image wallpaper easter egg.

**Changed**
- Removed the "悬浮窗 HUD" button from the sidebar; the overview tools grid now has a **悬浮窗 HUD** card that opens a HUD page
- HUD page: open button + detail level, text/background colour, transparent background, text depth, opacity, font size, click-through and hotkeys — no bridge status or notifications
- Sidebar "设置" now only holds the **notifications** switch; bridge status stays in the top-right capsule
- Bridge plugin bumped to `1.3.1-beta1` (no interface change)

**Easter egg**
- Drop an image (png / jpg / bmp / gif / tif) on the home page to set it as wallpaper (copied to `%LOCALAPPDATA%\dsh-toolbox\wallpaper.*`, kept across restarts)
- Right-click the home page → 移除壁纸; a translucent veil keeps text readable

## [1.3.0] - 2026-12-15

### 中文

**更名**
- 原 DSH 外部工具 更名为 **DSH 工具箱 / DSH Toolbox**（标题、关于页、窗口图标等同步）

**新增：悬浮窗 HUD**
- 半透明置顶小窗：实时显示当前会话的 assistant 文本流、💭 思考过程、🔧 操作（工具名 + 参数）和 ↳ 结果
- 顶部显示当前会话，可点「切换会话」复用修复工具的 WorkspaceSessionPicker 选择
- 底部一行输入框，Enter 经桥接插件发到当前会话
- 等待授权时弹出置顶确认条：`允许 / 拒绝 / 打开 DSH`；约 12 秒无人处理自动交回 DSH 桌面弹窗
- 任务完成时弹自制 Toast 通知（圆角、应用图标、点击回到 DSH），可在设置里关掉
- 可拖四边/四角调大小、全屏/还原；位置和大小会记住；支持点击穿透
- 托盘图标 + 菜单；8 个可调整的全局快捷键（默认 `Ctrl+Alt+H` 显示/隐藏，`Ctrl+Alt+F` 全屏，`Ctrl+Alt+T` 穿透，`Ctrl+Alt+S` 切换会话，`Ctrl+Alt+=`/`-` 字号，`Ctrl+Alt+]`/`[` 透明度）

**新增：桥接插件 `dsh-toolbox-bridge`（1.3.0）**
- 可在 DSH 的「插件 → 安装」里输入 `dsh-toolbox-bridge` 安装（npm 包；也可用离线 `bridge\install.ps1` / `uninstall.ps1`）
- 只监听 `127.0.0.1` 的随机端口，用随机 token 鉴权；状态写到 `%LOCALAPPDATA%\dsh-toolbox\bridge.json`
- 接口：`/health`、`/events`、`/send`、`/approval`、`/config`；事件来自 `agent/assistant-stream`（文本 / reasoning delta）、`session/event`（`tool/call`、`tool/result`、带 reason 的 `turn/end`）和 `approval/request`
- 插件图标与中英双语说明

**新增：工具箱「设置」**
- 通知开关、悬浮窗内容详细度（简洁 / 标准 / 详细）、透明度、字号、点击穿透
- 字体颜色、背景颜色（预设带名字，也可填 `#RRGGBB`）、文字深浅、透明背景
- 悬浮窗快捷键（8 个，修饰键 + 按键）
- 悬浮窗固定文字会随背景明暗自适应（深底浅字 / 浅底深字）

**新增：桥接状态提示**
- 主窗口右上角状态胶囊：**运行中（绿）/ 未运行（红）/ 未安装（灰）**
- 未安装时下方提示：在插件安装输入 dsh-toolbox-bridge 即可安装桥接插件
- 未安装或未运行时点「悬浮窗 HUD」会提示：请安装或开启桥接插件

**改进**
- 主窗口左侧导航可滚动，窗口变矮时底部信息不再被裁掉

**说明**
- 工具箱与桥接插件版本号一致：`1.3.0`
- 授权提示为置顶确认条 + Toast，不是 Windows 系统通知按钮
- 发布 npm 前需 `npm login`，在 `bridge/` 目录执行 `npm publish`

### English

**Renamed**
- Formerly DSH External Tools, renamed to **DSH Toolbox**

**New: floating HUD**
- Translucent always-on-top window showing the current session's assistant stream, 💭 reasoning, 🔧 tool calls (name + arguments) and ↳ results
- "切换会话" reuses the repair window's WorkspaceSessionPicker; one-line input sends to the current session through the bridge
- Approval card: 允许 / 拒绝 / 打开 DSH (falls back to DSH's own dialog after ~12 s)
- Custom completion Toast (rounded, app icon, click returns to DSH), can be turned off in settings
- Drag edges/corners to resize, fullscreen/restore, remembers position/size, click-through
- Tray icon and menu; 8 adjustable global hotkeys (defaults: Ctrl+Alt+H toggle, Ctrl+Alt+F fullscreen, Ctrl+Alt+T click-through, Ctrl+Alt+S sessions, Ctrl+Alt+= / - font size, Ctrl+Alt+] / [ opacity)

**New: bridge plugin `dsh-toolbox-bridge` (1.3.0)**
- Install in DSH via Plugins → Install by entering `dsh-toolbox-bridge` (npm; offline `bridge\install.ps1` / `uninstall.ps1` also available)
- Loopback only on a random 127.0.0.1 port, random token auth; state in `%LOCALAPPDATA%\dsh-toolbox\bridge.json`
- API: `/health`, `/events`, `/send`, `/approval`, `/config`; events from `agent/assistant-stream`, `session/event` (`tool/call`, `tool/result`, `turn/end` with reason) and `approval/request`
- Plugin icon and bilingual description

**New: Toolbox "设置"**
- Notifications, HUD detail level (concise / standard / detailed), opacity, font size, click-through
- Text colour, background colour (named presets or `#RRGGBB`), text depth, transparent background
- 8 configurable HUD hotkeys
- Fixed HUD chrome auto-contrasts against the background

**New: bridge status**
- Capsule at the top-right of the main window: running (green) / not running (red) / not installed (grey)
- When missing: "在插件安装输入 dsh-toolbox-bridge 即可安装桥接插件"
- Clicking the HUD without a running bridge says "请安装或开启桥接插件"

**Improved**
- The left navigation scrolls on short windows

**Notes**
- Toolbox and bridge plugin share version `1.3.0`
- Approval prompts are a topmost card plus a Toast, not native Windows toast buttons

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
