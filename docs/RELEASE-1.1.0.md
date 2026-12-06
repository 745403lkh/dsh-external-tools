## v1.1.0 — 全量备份 / Full backup

### 中文

1.1.0 在 1.0.1 的 WPF 原生界面上加入完整的本地备份与恢复：配置、会话、附件、插件数据、可选工作区和 `link:` 插件源码可以按档位备份，并可从历史备份恢复。

**新增**
- 全量备份五个档位：配置快照（最小）、标准全量、完整全量、仓鼠模式、自定义
- 配置快照：profile 配置 + DSH 全局设置
- 标准全量：配置 + 设置 + 会话 + 附件 + 插件数据 + 工作区索引
- 完整全量：再加 `link:` 插件源码和已登记工作区文件
- 仓鼠模式：再加 `node_modules`、浏览器 engine、runtime、缓存和日志
- 自定义：逐项勾选备份块、工作区和排除 glob，适合只备份一部分数据
- 备份历史：显示时间、档位、体积和文件数；支持打开目录和从清单恢复
- 恢复前自动为配置/设置生成安全副本
- 保留原有 `package.json` 备份列表和恢复入口

**改进**
- 默认备份目录改为 `%LOCALAPPDATA%\dsh-external-tools\full-backups`，避免写入 profile 被系统或运行环境拦截
- 备份前可估算体积、文件数和目标盘剩余空间
- 备份/恢复在后台线程执行，界面不冻结，可取消
- 备份清单记录档位、来源路径、排除规则、文件数和警告，恢复时不假设“全量包必须全恢复”
- 应用标题、关于页和页脚版本统一为 1.1.0

**修复**
- 修复备份历史行「打开」按钮左半边被固定列宽裁切的问题

**边界说明**
- 1.1.0 不备份 `.credentials.yaml`；凭据加密留到后续版本
- 恢复按备份清单中的原始路径写回，暂不支持工作区路径重映射
- DSH 运行时备份会话/工作区可能得到不一致的快照，建议先退出 DSH

### English

1.1.0 adds full local backup and restore on top of the native WPF UI from 1.0.1. Configuration, sessions, attachments, plugin data, selected workspaces, and `link:` plugin sources can be backed up by tier and restored from history.

**Added**
- Five backup tiers: Config snapshot (smallest), Standard, Full, Hamster, Custom
- Config snapshot: profile configuration plus DSH global settings
- Standard: configuration + settings + sessions + attachments + plugin data + workspace index
- Full: also `link:` plugin sources and registered workspace files
- Hamster: also `node_modules`, browser engine, runtime, caches, and logs
- Custom: choose backup blocks, workspaces, and exclude globs individually
- Backup history with time, tier, size, and file count; open folder or restore from manifest
- Automatic safety copy of configuration/settings before restore
- Existing `package.json` backup list and restore entry are preserved

**Changed**
- Default backup root is now `%LOCALAPPDATA%\dsh-external-tools\full-backups`, avoiding profile write restrictions
- Estimate size, file count, and free space before backing up
- Backup and restore run in the background, keep the UI responsive, and can be cancelled
- The manifest records tier, source paths, exclude rules, file counts, and warnings; restore does not assume a full backup must be restored in full
- App title, About page, and footer now report 1.1.0 consistently

**Fixed**
- The left half of the "Open" button in backup history was clipped by a fixed-width column

**Limitations**
- 1.1.0 does not back up `.credentials.yaml`; credential encryption is planned for a later release
- Restore writes back to the original paths recorded in the manifest; workspace path remapping is not implemented yet
- Backing up sessions/workspaces while DSH is running may produce an inconsistent snapshot; quit DSH first when possible

### 运行要求 / Requirements

- Windows 10 / 11
- 单文件 EXE，不需要安装器或 DSH 插件
- `highestAvailable` manifest：管理员账号启动会请求 UAC，标准账号仍可运行
- Single EXE; no installer or DSH plugin required
- `highestAvailable` manifest: UAC is requested for administrator accounts; standard accounts can still run

### 许可 / License

MIT。WPF / .NET 由 Microsoft 以 MIT 许可证提供。自包含单文件包含 .NET 运行时，分发时需保留 `dotnet-LICENSE.txt` 与 `dotnet-ThirdPartyNotices.txt`。本项目与 Microsoft 无隶属或官方背书关系。

MIT. WPF / .NET are provided by Microsoft under the MIT License. The self-contained single file includes the .NET runtime; keep `dotnet-LICENSE.txt` and `dotnet-ThirdPartyNotices.txt` when redistributing. This project is not affiliated with or endorsed by Microsoft.
