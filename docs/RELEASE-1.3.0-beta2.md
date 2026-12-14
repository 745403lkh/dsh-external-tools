## v1.3.0-beta2 — 修复桥接安装的 BOM 问题 / Fix the bridge installer BOM

### 中文

beta1 的 `bridge/install.ps1` 在 Windows PowerShell 5.1 下用 `Set-Content -Encoding UTF8` 改了 profile 的 `package.json`，写出带 BOM 的 UTF-8。DSH 读取它时用 `JSON.parse`，BOM 让解析直接抛 `SyntaxError: Unexpected token '﻿'`，于是重启失败、插件列表也读不出来。

**修复**
- `install.ps1` / `uninstall.ps1` 改为 `[IO.File]::WriteAllText(..., UTF8Encoding($false))`，写入前用 `JSON.parse` 验证，失败自动还原备份
- 工具箱主窗口左侧新增 **「桥接插件：安装/卸载」** 按钮（`BridgeInstaller.cs`）：不再依赖 PowerShell，复制插件到 `%LOCALAPPDATA%\dsh-toolbox\bridge`、建 junction、改 `package.json`（无 BOM、带校验）、自动备份
- 读写 `package.json` 时剥离旧 BOM
- 桥接插件与工具箱版本号一致：`1.3.0-beta2`

**修复步骤（beta1 已装过的机器）**
1. 打开 `dsh-toolbox-1.3.0-beta2.exe`
2. 左侧点「桥接插件：安装/卸载」，若显示已安装 → 卸载，再点一次安装
3. 重启 DSH，打开悬浮窗，标题应显示「已连接 · v1.3.0-beta2」

**说明**
- 这是 1.3.0 的第二个测试版，只做本地测试包
- 授权提示仍是置顶确认条 + 托盘气泡，不是 Windows 系统通知按钮
- 悬浮窗文案暂为中文

### English

beta1's `bridge/install.ps1` ran under Windows PowerShell 5.1, where `Set-Content -Encoding UTF8` writes a BOM. DSH reads the profile `package.json` with `JSON.parse`, so the restart failed with `SyntaxError: Unexpected token '﻿'` and the plugin list could not load.

**Fixed**
- `install.ps1` / `uninstall.ps1` write with `UTF8Encoding($false)`, verify with `JSON.parse` and restore the backup on failure
- New **桥接插件：安装/卸载** button in the toolbox (`BridgeInstaller.cs`) does the whole install without PowerShell: copies to `%LOCALAPPDATA%\dsh-toolbox\bridge`, creates the junction, edits `package.json` without a BOM and verifies before replacing
- BOM is stripped on read
- Toolbox and plugin version stay aligned: `1.3.0-beta2`

**Recovery from beta1**
1. Start `dsh-toolbox-1.3.0-beta2.exe`
2. Click 「桥接插件：安装/卸载」: uninstall if it shows installed, then install again
3. Restart DSH and open the HUD; the header should read "已连接 · v1.3.0-beta2"

**Notes**
- Second 1.3.0 beta, local test build
- Approval prompts are still a topmost card plus a tray balloon, not native Windows toast buttons
- HUD labels remain Chinese-only

### 运行要求 / Requirements

- Windows 10 / 11，DSH 0.3.0-rc.1（更新的系列按“版本较新（未验证）”运行）
- 单文件 EXE；HUD 需要安装桥接插件，其余功能独立可用
- `highestAvailable` manifest：管理员账号启动会请求 UAC

### 许可 / License

MIT。WPF / .NET 由 Microsoft 以 MIT 许可证提供。自包含单文件包含 .NET 运行时，分发时需保留 `dotnet-LICENSE.txt` 与 `dotnet-ThirdPartyNotices.txt`。本项目与 Microsoft 无隶属或官方背书关系。
