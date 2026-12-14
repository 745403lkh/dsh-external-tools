## v1.2.0 — 会话日志修复 / Conversation log repair

### 中文

1.2.0 在 1.1.0 的全量备份上加入会话日志的检查、修复与从备份恢复：DSH 打不开、会话从列表里消失、消息顺序错乱时，可以先检查再修复；同时适配 DSH 0.3.0-rc.1 的目录、版本校验与诊断口径。

**新增**
- 修复工具新增「会话打不开 / 对话消失 / 顺序错乱」：按工作区、会话选择，先检查再修复
- 可识别 seq 断号、重复、整体偏移，投递记录错误，引用序号越界，以及 `developer/message` 的 turn/step 非法
- 会话列表显示标题、修改时间、大小和短 ID，支持按标题、工作区或会话 ID 搜索
- 修复前自动备份 `.bak-时间`，修复后按 DSH 的 V4 规则复验；失败不会覆盖原日志
- 同一页可从任意 `.bak-时间` 备份一键恢复；恢复前把当前日志另存为新的备份，恢复本身也可以撤回
- 备份新增 DSH 0.3.0 的 `settings.json`、桌面设置 `desktop\settings.json`、插件操作日志 `plugin-operations\operations.jsonl`，以及 `ai-analyze`、`dsh-ai-cut` 插件数据
- 诊断新增 DSH 版本比对、桌面设置是否存在、认证 Cookie 库大小、插件操作失败统计与最近失败时间

**改进**
- 版本校验系列改为 `0.3.0`；更新的系列显示「版本较新（未验证）」并放行
- Web 端 CLI 定位兼容 asar 与解包布局；注册表没有记录时，从运行中的 `DeepSeek Harness.exe` 反查安装路径
- zstd 帧改为按帧结构遍历，重写时带校验和，与 DSH 自身写法一致
- seq 从 0 连续编号、会话头不写 seq，并同步重映射 `throughSeq`、`messageSeqs`、`headerSeq` 和压缩区间

**修复**
- 修复测试版修复工具把日志写坏（seq 整体 +2、`throughSeq` 写成总条数）导致会话从列表消失的问题

**说明**
- 修复会重写 `seq` 与投递记录，属破坏性操作；建议先退出 DSH，并保留自动备份
- 日志末尾有中断的 zstd 帧时会拒绝修复：先让 DSH 打开一次该会话完成尾部恢复
- 仍不处理磁盘损坏、凭据、插件依赖或 DSH 进程问题

### English

1.2.0 adds conversation-log inspection, repair, and restore-from-backup on top of the full backup from 1.1.0: when DSH will not open, a conversation disappears from the list, or events look out of order, you can check first and repair second. It also follows DSH 0.3.0-rc.1 directories, version gate, and diagnostics.

**Added**
- Repair Tools gains "conversation won't open / disappeared / out of order": pick a workspace and conversation, check first, then repair
- Detects seq gaps, duplicates and offsets, delivery-marker errors, out-of-range seq references, and invalid `developer/message` turn/step
- Conversation list shows title, modified time, size and short id, with search by title, workspace or id
- A `.bak-<time>` copy is written before repair and the result is re-validated with DSH's V4 rules; a failed repair never overwrites the log
- Restore from any `.bak-<time>` copy on the same page; the current log is saved as another backup first, so a restore can be undone
- Backups include DSH 0.3.0 `settings.json`, desktop `settings.json`, the plugin operation journal, and `ai-analyze` / `dsh-ai-cut` plugin data
- Diagnostics report the DSH version, desktop settings presence, auth-cookie store size, and plugin-operation failures with the latest failure time

**Changed**
- The verified series is `0.3.0`; a newer series runs as "newer, unverified"
- The Web CLI is located in both asar and unpacked layouts; without a registry entry the install path comes from a running `DeepSeek Harness.exe`
- zstd frames are walked structurally and rewritten with a checksum, matching DSH's own writer
- Seq is renumbered densely from 0 with no seq on the header, and `throughSeq`, `messageSeqs`, `headerSeq` and compaction ranges are remapped

**Fixed**
- The test-build repair wrote invalid logs (seq shifted by two, `throughSeq` set to the event count), which made DSH reject the conversation and drop it from the list

**Notes**
- Repair rewrites `seq` and delivery markers, so it is destructive: quit DSH first and keep the automatic backup
- A torn zstd frame at the end refuses repair; let DSH open the conversation once to recover the tail
- Disk damage, credentials, plugin dependencies, and DSH process problems remain out of scope

### 运行要求 / Requirements

- Windows 10 / 11
- 单文件 EXE，不需要安装器或 DSH 插件
- `highestAvailable` manifest：管理员账号启动会请求 UAC，标准账号仍可运行
- 适配 DSH 0.3.0-rc.1；更新的系列按“版本较新（未验证）”运行
- Single EXE; no installer or DSH plugin required
- `highestAvailable` manifest: UAC is requested for administrator accounts; standard accounts can still run
- Targets DSH 0.3.0-rc.1; newer series run as "newer, unverified"

### 许可 / License

MIT。WPF / .NET 由 Microsoft 以 MIT 许可证提供。自包含单文件包含 .NET 运行时，分发时需保留 `dotnet-LICENSE.txt` 与 `dotnet-ThirdPartyNotices.txt`。本项目与 Microsoft 无隶属或官方背书关系。

MIT. WPF / .NET are provided by Microsoft under the MIT License. The self-contained single file includes the .NET runtime; keep `dotnet-LICENSE.txt` and `dotnet-ThirdPartyNotices.txt` when redistributing. This project is not affiliated with or endorsed by Microsoft.
