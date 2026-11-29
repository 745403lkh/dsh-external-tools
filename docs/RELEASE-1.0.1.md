## v1.0.1 — WPF 原生界面重写 / Native WPF UI rewrite

### 中文

1.0.1 把界面层从 WinForms 重写为 WPF 原生页面，移除 `WindowsFormsHost` 托管；保留原内核和文件操作，补齐插件、备份、日志、诊断、重装等模块入口，并修复插件识别与窄窗口工具栏裁切。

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

1.0.1 rewrites the UI layer from WinForms to native WPF pages, removing `WindowsFormsHost` module hosting. The original kernel and file operations are preserved; plugin, backup, log, diagnosis and reinstall actions are restored; plugin detection and narrow-window toolbar clipping are fixed.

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

### 运行要求 / Requirements

- Windows 10 / 11
- 单文件 EXE，不需要安装器或 DSH 插件
- `highestAvailable` manifest：管理员账号启动会请求 UAC，标准账号仍可运行
- Single EXE; no installer or DSH plugin required
- `highestAvailable` manifest: UAC is requested for administrator accounts; standard accounts can still run

### 许可 / License

MIT。WPF / .NET 由 Microsoft 以 MIT 许可证提供。自包含单文件包含 .NET 运行时，分发时需保留 `dotnet-LICENSE.txt` 与 `dotnet-ThirdPartyNotices.txt`。本项目与 Microsoft 无隶属或官方背书关系。

MIT. WPF / .NET are provided by Microsoft under the MIT License. The self-contained single file includes the .NET runtime; keep `dotnet-LICENSE.txt` and `dotnet-ThirdPartyNotices.txt` when redistributing. This project is not affiliated with or endorsed by Microsoft.
