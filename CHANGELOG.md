# 更新日志 / Changelog

## [1.2.0-beta5] - 2026-12-13

适配 DSH 0.3.0-rc.1（桌面端从 0.2.2 升到 0.3.0）。会话日志修复与从备份恢复沿用 beta4，本版只处理新版本的目录、版本校验和诊断口径。仍为本地测试包。

### 中文

**适配**
- 版本校验系列改为 `0.3.0`；更新的系列显示“版本较新（未验证）”并放行，不再误报“版本不匹配”导致重装入口禁用
- Web 端 CLI 定位兼容两种 asar 布局：`app.asar\dsh\node_modules\@deepseek-ai\dsh\lib\bin.js` 与 `app.asar\dsh\lib\bin.js`，逐个探测存在性
- 找不到注册表记录时，从正在运行的 `DeepSeek Harness.exe` 进程反查安装路径（便携版/开发版可用）
- 备份新增 0.3.0 的 `%APPDATA%\@deepseek-ai\dsh-desktop\desktop\settings.json`、`settings.json`（DSH 全局设置）和插件操作日志 `plugin-operations\operations.jsonl`（高级项）
- 插件数据备份补充 `ai-analyze`、`dsh-ai-cut`

**诊断**
- 新增 DSH 版本与验证系列、桌面设置是否存在、认证 Cookie 库大小（旧版累积 `dsh-auth-*` 会报 Web authentication failed / 431；0.3 起自动清理）、插件操作记录失败统计与最近失败时间

**说明**
- beta5 只做本地测试包，没有发布到 GitHub 或 npm
- 仍不处理磁盘损坏、凭据、插件依赖或 DSH 进程问题

### English

Adapts to DSH 0.3.0-rc.1 (the desktop moved from 0.2.2 to 0.3.0). Session-log repair and restore-from-backup are unchanged from beta4; this build only follows the new directories, version gate and diagnostics. Local test build.

**Compatibility**
- The verified series is `0.3.0`; a newer series runs as "newer, unverified" instead of blocking reinstall
- The Web CLI is located in either asar layout (`dsh\node_modules\@deepseek-ai\dsh\lib\bin.js` or `dsh\lib\bin.js`) by probing for the file
- When no registry entry exists, the install path is recovered from a running `DeepSeek Harness.exe`
- Backups now include the 0.3.0 `desktop\settings.json`, `settings.json` and the plugin operation journal (`plugin-operations\operations.jsonl`, advanced)
- Plugin data adds `ai-analyze` and `dsh-ai-cut`

**Diagnostics**
- Reports the DSH version against the verified series, whether desktop settings exist, the auth-cookie store size (old builds accumulated `dsh-auth-*` until HTTP 431; 0.3 cleans them up), and plugin-operation failures with the latest failure time

## [1.2.0-beta4] - 2026-12-12

修复 beta3 会话修复功能的严重缺陷：修完的日志不符合 DSH 的 V4 校验，DSH 打开时报“不是 dense / 投递记录非法”，会话会从列表里消失。beta4 同时把“对话消失”纳入可修复范围。当前仍为本地测试包，未发布到 GitHub / npm。

### 中文

**修复**
- 不再把会话头当成第 1 条事件：会话头不写 `seq`，事件 `seq` 从 0 开始连续编号（DSH 要求 `seq` 等于事件位置）
- `session-log-deepseek/delivery-accepted` 的 `throughSeq` 按旧→新 seq 映射重写，并保证早于标记自身，不再统一写成事件总数
- 重写日志时 zstd 帧带校验和，与 DSH 自己的写法一致
- 复验改为按 DSH 的真实规则：会话头字段、`seq` 连续、`throughSeq` 早于标记、引用序号早于自身、`developer/message` 的 turn/step 为正
- 帧解析改为按帧结构逐帧遍历，不再在压缩数据里搜索魔数（避免误截断）

**新增**
- 「会话打不开 / 对话消失 / 顺序错乱」：可识别并修复 seq 断号/重复/整体偏移、投递记录错误、引用序号错误（标题 `messageSeqs`、`command/done.sourceEventSeq`、压缩区间）
- 修复工具内置「从备份恢复」：列出会话目录下的 `.bak-时间` 备份（显示时间、大小、事件数），一键回滚；恢复前会把当前日志另存为新的 `.bak-时间`，所以恢复本身也能撤回
- 扫描结果显示帧数、校验和状态和问题类型，修复前后都能复验
- 修复仍只调整编号与无效的 turn/step，不改用户、助手、工具内容；失败不覆盖原日志

**说明**
- 修复会重写 `seq` 和投递记录，属于破坏性操作，务必保留自动生成的 `.bak-时间` 备份；建议先退出 DSH
- 日志末尾有被中断的 zstd 帧时拒绝修复，先让 DSH 打开一次完成尾部恢复

### English

Fixes a serious defect in the beta3 session repair: the rewritten logs violated DSH's V4 validation ("event is not dense" / invalid delivery marker), so DSH rejected the session and it disappeared from the list. beta4 also makes "conversation disappeared" a repairable case. Still a local test build.

**Fixed**
- The session header is no longer treated as event 0: the header carries no `seq`, and event `seq` is dense from 0 (DSH requires `seq` to equal the event position)
- `session-log-deepseek/delivery-accepted` `throughSeq` is remapped through the old→new seq table and stays before its own marker, instead of being overwritten with the event count
- Rewritten zstd frames now carry a checksum, matching what DSH writes
- Verification now applies DSH's real rules: header fields, dense `seq`, `throughSeq` before its marker, references before their own event, positive developer turn/step
- Frame parsing walks the zstd frame structure instead of searching for magic bytes inside compressed data

**Added**
- "Conversation won’t open / disappeared / order error" now repairs seq gaps, duplicates and offsets, delivery markers, and seq references (title `messageSeqs`, `command/done.sourceEventSeq`, compaction ranges)
- Built-in "restore from backup": lists the `.bak-<time>` copies next to the session (time, size, event count) and rolls back in one click; the current log is first saved as another `.bak-<time>`, so a restore can be undone
- Scan reports frame count, checksum state and issue types; both scan and post-repair verification run the same rules
- Repair still never touches user, assistant or tool content, and a failed repair never overwrites the log


## [1.2.0-beta3] - 2026-12-06

对比上一正式版 1.1.0：修复工具新增会话日志检查与修复，并修正会话标题、滚动和中文字形。当前为本地测试包，未发布到 GitHub / npm。

### 中文

**新增**
- 修复工具新增「会话打不开 / 顺序错乱」：按工作区、会话选择，先检查再修复
- 会话列表显示标题、修改时间、大小和短 ID，支持按标题、工作区或会话 ID 搜索
- 只调整 `developer/message` 的 `turn/step` 错位和顺序，不改用户、助手、工具内容
- 修复前自动备份 `session.v4.jsonl.zstd`，修复后复验；失败不会覆盖原日志

**修复**
- 会话列表优先显示 DSH 中用户重命名后的标题：读取日志末尾 `session/title`（`source.kind = "user"`），回退到 DSH 标题或首条用户消息
- 会话列表改为受高度约束的滚动区域，滚动条和鼠标滚轮可用
- 中文字体改为 `Microsoft YaHei UI` 优先，并显式设置 `zh-CN`，避免回退到日文字形

**说明**
- beta3 只做本地测试包，没有发布到 GitHub 或 npm
- 扫描和修复只针对会话日志顺序，不处理磁盘损坏、凭据、插件依赖或 DSH 进程问题
- 运行中的 DSH 可能正在写会话，建议先退出 DSH 再修复；修复会重新编号日志

### English

Compared to the previous stable 1.1.0: the Repair Tools page gains conversation-log inspection and repair, plus fixes for titles, scrolling, and Chinese glyphs. This is a local test build, not published to GitHub or npm.

**Added**
- New "Conversation won’t open / order error" repair: pick a workspace and conversation, check first, then repair
- Conversation list shows title, modified time, size, and short ID, with search by title, workspace, or conversation ID
- Only `developer/message` `turn/step` misordering is fixed; user, assistant, and tool content is untouched
- The original `session.v4.jsonl.zstd` is backed up before repair and re-validated afterwards; a failed repair never overwrites it

**Fixed**
- Conversation titles prefer a user rename from DSH: the tail `session/title` event (`source.kind = "user"`) wins, falling back to the DSH title or the first user message
- The conversation list scrolls inside a height-constrained region with a working scrollbar and mouse wheel
- Chinese text prefers `Microsoft YaHei UI` with an explicit `zh-CN` language, avoiding fallback to Japanese glyphs

**Notes**
- beta3 is a local test build; it is not published to GitHub or npm
- Scanning and repair cover conversation-log ordering only — not disk damage, credentials, plugin dependencies, or DSH processes
- Quit DSH before repairing, since a running DSH may be writing the conversation; repair renumbers the log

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
