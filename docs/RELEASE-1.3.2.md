## 中文

- 设置中可切换蔚蓝档案、原版、方块像素和蓝鲸娘四套主题，选择保存在本机。Windows x64 仍为自包含单文件。
- 加强备份完整性检查与恢复回滚，修复自定义备份中独立工作区索引的恢复问题。
- 改进会话修复、配置写入和桥接授权检查。桥接安装或卸载提交配置失败时尝试恢复原目录联接。

下载 `dsh-toolbox-1.3.2.exe`。使用 HUD 时请同步更新桥接插件，配套包为 `dsh-toolbox-bridge-1.3.2.tgz`。本次仅发布到 GitHub。修复会话或恢复备份前请退出 DSH。

## English

- Choose between Blue Archive, Classic, MC and DeepSeek Whale in Settings. The Windows x64 executable remains self-contained.
- Improved backup integrity checks and rollback, including restoration of standalone workspace indexes.
- Hardened session repair, profile writes and bridge approvals. Bridge installation and removal now attempt to restore the previous junction on profile commit failure.

Use the matching 1.3.2 bridge archive for HUD features. Close DSH before restoring backups or repairing sessions.
