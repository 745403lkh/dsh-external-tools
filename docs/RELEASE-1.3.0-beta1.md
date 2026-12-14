## v1.3.0-beta1 — DSH 工具箱：悬浮窗 HUD / Floating HUD

### 中文

1.3.0-beta1 更名 **DSH 工具箱 / DSH Toolbox**，加入半透明置顶的悬浮窗 HUD 与桥接插件：DSH 操作电脑时，可以一边看清被操作的软件，一边看 AI 的实时输出，并用一行输入继续指挥它。

**新增**
- 悬浮窗 HUD：半透明置顶、可拖动，实时显示当前会话的 assistant 文本流与最近对话
- 一行输入框：Enter 经桥接插件发到 DSH 当前会话，不抢焦点
- 桥接插件 `dsh-toolbox-bridge`（版本号与工具箱一致：1.3.0-beta1）：只绑定 127.0.0.1 的本地 HTTP + 一次性令牌
- 授权确认条：`允许 / 拒绝 / 打开 DSH`；12 秒无人处理、请求被取消或工具箱掉线时自动交回 DSH 桌面弹窗，绝不自动允许
- 任务完成（assistant 流结束）弹托盘气泡，点击回到 DSH
- 全局热键 `Ctrl+Alt+H` 显示/隐藏；托盘菜单切换点击穿透；记住位置、透明度、字号
- 主窗口左侧「悬浮窗 HUD」按钮，或 `--hud` 启动参数直接打开
- 桥接插件安装/卸载脚本：`bridge\install.ps1`、`bridge\uninstall.ps1`

**安装桥接插件**
1. 解压发布包，双击 `dsh-toolbox-1.3.0-beta1.exe` 打开工具箱
2. 在工具箱目录执行 `powershell -ExecutionPolicy Bypass -File .\bridge\install.ps1`（会先备份 profile 的 package.json）
3. 重启 DSH；打开悬浮窗，标题栏显示「已连接 · v1.3.0-beta1」即成功

**说明**
- 这是 1.3.0 的第一个测试版，只做本地测试包
- 授权提示是置顶确认条 + 托盘气泡，不是 Windows 系统通知按钮
- 悬浮窗文案暂为中文
- 旧的会话修复 / 备份恢复 / 诊断 / 0.3.0 适配全部保留

### English

1.3.0-beta1 renames the tool to **DSH 工具箱 / DSH Toolbox** and adds a translucent always-on-top HUD plus a host bridge plugin: watch the app DSH is operating and the AI output at the same time, and keep steering with a one-line input.

**Added**
- HUD: translucent, always-on-top, draggable; shows the live assistant text stream and recent messages
- One-line input sent through the bridge to the current DSH session without stealing focus
- Bridge plugin `dsh-toolbox-bridge` (version locked to the toolbox: 1.3.0-beta1): loopback-only HTTP with a one-time token
- Approval card `允许 / 拒绝 / 打开 DSH`; 12-second lease, abort or missing toolbox delegates with `next()` to the DSH desktop prompt — never auto-allowed
- Tray balloon when the assistant stream ends; click to return to DSH
- Global hotkey Ctrl+Alt+H, tray click-through toggle, remembered position/opacity/font size
- "悬浮窗 HUD" button in the main window or the `--hud` switch
- `bridge\install.ps1` / `bridge\uninstall.ps1`

**Install the bridge**
1. Unpack the release and run `dsh-toolbox-1.3.0-beta1.exe`
2. From the toolbox folder run `powershell -ExecutionPolicy Bypass -File .\bridge\install.ps1` (backs up the profile package.json first)
3. Restart DSH; the HUD header shows "已连接 · v1.3.0-beta1"

**Notes**
- First 1.3.0 beta, local test build
- Approval uses a topmost confirmation card plus a tray balloon, not native Windows toast buttons
- HUD labels are Chinese-only for now
- Session repair, restore, backup, diagnostics and DSH 0.3.0 support are unchanged

### 运行要求 / Requirements

- Windows 10 / 11，DSH 0.3.0-rc.1（更新的系列按“版本较新（未验证）”运行）
- 单文件 EXE，不需要安装器或 DSH 插件即可使用原有功能；HUD 需要安装桥接插件
- `highestAvailable` manifest：管理员账号启动会请求 UAC
- Single EXE; the HUD requires the bridge plugin, the rest works standalone
- `highestAvailable` manifest: UAC is requested for administrator accounts

### 许可 / License

MIT。WPF / .NET 由 Microsoft 以 MIT 许可证提供。自包含单文件包含 .NET 运行时，分发时需保留 `dotnet-LICENSE.txt` 与 `dotnet-ThirdPartyNotices.txt`。本项目与 Microsoft 无隶属或官方背书关系。

MIT. WPF / .NET are provided by Microsoft under the MIT License. The self-contained single file includes the .NET runtime; keep `dotnet-LICENSE.txt` and `dotnet-ThirdPartyNotices.txt` when redistributing. This project is not affiliated with or endorsed by Microsoft.
