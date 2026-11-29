# DSH 外部工具 1.0.1 / DSH External Tools 1.0.1

发布日期：2026-11-29

## 中文

1.0.1 是界面层重写版本：保留原有内核、模块逻辑和文件操作，把主界面和全部模块页改为 WPF 原生实现，不再使用 `WindowsFormsHost` 承载模块。

### 主要变化

- 首页、插件控制、安全模式、备份恢复、Web、诊断、日志、修复、重装、关于全部改为 WPF。
- 插件页使用 `DataGrid`：状态 / 插件 / 版本 / 备注四列，支持多选、批量启用/禁用、详情、README、打开目录、npm 更新和筛选。
- 恢复“DSH 运行时强制写入”和 profile/DSH 状态。
- 模块标题、描述跟随中文 / English / 跟随系统切换。
- 修复 bundle 数组兼容问题，插件启用状态不再全部显示为禁用。
- 修复窄窗口下插件、日志、诊断工具栏被裁切。
- 保留原 About 信息，并加入项目链接、作者主页、MIT、WPF/.NET 与第三方声明。

### 运行要求

- Windows 10 / 11
- 单文件 EXE，不需要安装器或 DSH 插件
- 使用 `highestAvailable` manifest；管理员账号启动会请求 UAC，标准账号仍可运行

### 已知限制

- 本版未加入深色模式。
- 模块操作中的部分系统确认框仍来自原内核。
- 仍需在更多 DPI 比例和屏幕尺寸下继续做人工验收。

### 许可

MIT。WPF / .NET 由 Microsoft 以 MIT 许可证提供。自包含单文件包含 .NET 运行时，分发时需保留 `dotnet-LICENSE.txt` 与 `dotnet-ThirdPartyNotices.txt`。本项目与 Microsoft 无隶属或官方背书关系。

---

## English

1.0.1 rewrites the UI layer. The existing kernel, module logic and file operations are preserved; the shell and every module page are now native WPF, with no `WindowsFormsHost` module hosting.

### Highlights

- Home, plugin control, safe mode, backup & restore, Web, diagnosis, logs, repair, reinstall and about are all WPF.
- Plugin control uses a `DataGrid` with status / plugin / version / notes columns, multi-select batch enable/disable, details, README, open folder, npm update and filtering.
- Restored "force write while DSH runs" and profile/DSH status.
- Page titles and descriptions follow Chinese / English / Follow system.
- Fixed bundle-array compatibility so plugin enabled states are no longer all reported as disabled.
- Fixed clipped plugin, log and diagnosis toolbars at narrow widths.
- Preserved the original About content and added project, author, MIT, WPF/.NET and third-party notices.

### Requirements

- Windows 10 / 11
- Single EXE; no installer or DSH plugin required
- `highestAvailable` manifest: UAC is requested for administrator accounts; standard accounts can still run

### Known limitations

- Dark mode is not included in this release.
- Some system confirmations in module operations still come from the original kernel.
- More DPI scales and screen sizes still need manual validation.

### License

MIT. WPF / .NET are provided by Microsoft under the MIT License. The self-contained single file includes the .NET runtime; keep `dotnet-LICENSE.txt` and `dotnet-ThirdPartyNotices.txt` when redistributing. This project is not affiliated with or endorsed by Microsoft.
