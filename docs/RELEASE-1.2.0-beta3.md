# DSH 外部工具 1.2.0 beta3

Windows 单文件版，自包含 .NET 8，无需另装 SDK。这是本地测试包，没有发布到 GitHub 或 npm。

## 本版新增

- 修复工具新增「会话打不开 / 顺序错乱」。
- 按工作区、会话选择；会话列表显示标题、修改时间、大小和短 ID，支持搜索。
- 只调整 `developer/message` 的 `turn/step` 错位和顺序，不改用户、助手、工具内容。
- 修复前自动备份原始 `session.v4.jsonl.zstd`，修复后复验；失败不会覆盖原日志。

## beta3 修复

- 会话列表优先显示 DSH 中用户重命名后的标题。
- 读取会话日志末尾的 `session/title` 事件，优先 `source.kind = "user"`；没有自定义名时回退到 DSH 标题或第一条用户消息。
- 会话列表改为受高度约束的滚动区域，显示滚动条，鼠标滚轮可用。
- 中文字体改为 `Microsoft YaHei UI` 优先，并显式设置 `zh-CN`，避免回退到日文字形。

## 运行

1. 双击 `DSH外部工具-1.2.0-beta3.exe`。
2. 程序需要管理员权限，Windows 会弹 UAC，请允许。
3. 左侧进入「修复工具」，点「会话打不开 / 顺序错乱」。
4. 选择工作区和会话，先点「检查这个会话」；确认问题后点「修复并备份」。

如果系统拦截单文件解压，可双击 `启动-1.2.0-beta3.cmd`，它会把解压目录放在程序旁边。

## 注意

- 这是 beta3，只做本地测试包，没有发布到 GitHub 或 npm。
- 扫描和修复只针对会话日志顺序；不处理磁盘损坏、凭据、插件依赖或 DSH 进程问题。
- 修复会重新编号日志；原始文件保留为 `.bak-时间` 备份。
- 运行中的 DSH 可能正在写会话，建议先退出 DSH 再修复。

## 文件

- `DSH外部工具-1.2.0-beta3.exe`：主程序
- `启动-1.2.0-beta3.cmd`：备用启动器
- `LICENSE-MIT.txt`、`dotnet-LICENSE.txt`、`dotnet-ThirdPartyNotices.txt`：许可与第三方声明

## Release notes (English)

DSH External Tools 1.2.0 beta3 — Windows single-file build on self-contained .NET 8; no SDK required. This is a local test build, not published to GitHub or npm.

- Repair Tools gains “Conversation won’t open / order error”: pick a workspace and conversation, check first, then repair.
- Only `developer/message` `turn/step` ordering is fixed; message content is untouched.
- The original `session.v4.jsonl.zstd` is backed up as `.bak-<time>` and the repaired log is re-validated before replacing it.
- beta3 fixes: prefer user-renamed titles from the tail `session/title` event; height-constrained conversation list with mouse-wheel scrolling; Chinese text uses Microsoft YaHei UI with an explicit zh-CN language.
- Quit DSH before repairing. Scanning and repair cover conversation-log ordering only.
