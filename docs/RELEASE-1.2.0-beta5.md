# DSH 外部工具 1.2.0 beta5

Windows 单文件版，自包含 .NET 8，无需另装 SDK。这是本地测试包，没有发布到 GitHub 或 npm。

## 这一版做了什么

DSH 桌面端从 0.2.2 升到 0.3.0-rc.1。beta5 只做兼容：版本校验、备份项、诊断口径跟上新版本目录；会话日志修复和「从备份恢复」沿用 beta4，没有改动行为。

- 版本校验系列改为 `0.3.0`；更新的系列显示「版本较新（未验证）」并放行，不再误报「版本不匹配」把重装入口禁用
- Web 端 CLI 定位兼容两种 asar 布局：`resources\app.asar\dsh\node_modules\@deepseek-ai\dsh\lib\bin.js` 和 `resources\app.asar\dsh\lib\bin.js`，逐个探测
- 注册表里找不到时，从正在运行的 `DeepSeek Harness.exe` 进程反查安装路径，便携版和开发版也能用
- 备份新增 0.3.0 的桌面设置 `%APPDATA%\@deepseek-ai\dsh-desktop\desktop\settings.json`、`settings.json`，以及插件操作日志 `plugin-operations\operations.jsonl`（高级项）
- 插件数据备份补充 `ai-analyze`、`dsh-ai-cut`

## 诊断页新增

- **DSH 版本**：显示安装版本、与本工具验证系列的比对结果
- **桌面设置**：`desktop\settings.json` 是否存在
- **认证 Cookie 库**：`Network\Cookies` 大小。旧版 DSH 每次启动都会累积一条 `dsh-auth-*`，约 70 次后请求头超过 16 KB，本地服务返回 431，欢迎页报 `Web authentication failed`；0.3 起认证 Cookie 只在内存里并会自动清理旧条目。仍打不开时退出 DSH，删除 `Cookies` 与 `Cookies-journal` 即可
- **插件操作记录**：`plugin-operations\operations.jsonl` 的失败条数与最近失败时间；0.3 的更新流程失败会保留或回滚已装版本

## 运行

1. 双击 `DSH外部工具-1.2.0-beta5.exe`。
2. 程序需要管理员权限，Windows 会弹 UAC，请允许。
3. 左侧进入「修复工具」，可做「会话打不开 / 对话消失 / 顺序错乱」检查、修复与从备份恢复。

如果系统拦截单文件解压，可双击 `启动-1.2.0-beta5.cmd`，它会把解压目录放在程序旁边。

## 注意

- 这是 beta5，只做本地测试包，没有发布到 GitHub 或 npm。
- 会话修复会重写 `seq` 编号和投递记录，属破坏性操作，请保留自动备份；建议先退出 DSH 再修复。
- 仍不处理磁盘损坏、凭据、插件依赖或 DSH 进程问题。

## 文件

- `DSH外部工具-1.2.0-beta5.exe`：主程序
- `启动-1.2.0-beta5.cmd`：备用启动器
- `LICENSE-MIT.txt`、`dotnet-LICENSE.txt`、`dotnet-ThirdPartyNotices.txt`：许可与第三方声明

## Release notes (English)

DSH External Tools 1.2.0 beta5 — Windows single-file build on self-contained .NET 8. Local test build, not published to GitHub or npm.

DSH desktop moved from 0.2.2 to 0.3.0-rc.1. beta5 is a compatibility release; conversation-log repair and restore-from-backup are unchanged from beta4.

- The verified series is `0.3.0`; a newer series runs as "newer, unverified" instead of blocking reinstall
- The Web CLI is located in either asar layout (`app.asar\dsh\node_modules\@deepseek-ai\dsh\lib\bin.js` or `app.asar\dsh\lib\bin.js`)
- Without a registry entry, the install path comes from a running `DeepSeek Harness.exe`
- Backups include 0.3.0 `desktop\settings.json`, `settings.json` and the plugin operation journal (advanced)
- Plugin data adds `ai-analyze` and `dsh-ai-cut`

Diagnostics add the DSH version against the verified series, whether desktop settings exist, the auth-cookie store size (old builds accumulated `dsh-auth-*` until HTTP 431; 0.3 cleans them up), and plugin-operation failures with the latest failure time.
