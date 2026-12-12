# DSH 外部工具 1.2.0 beta4

Windows 单文件版，自包含 .NET 8，无需另装 SDK。这是本地测试包，没有发布到 GitHub 或 npm。

## 这一版修了什么

beta3 的「会话日志修复」有一个严重缺陷：修完之后写出的日志不符合 DSH 的 V4 校验，DSH 打开时会报 `format v4 event N is not dense` 或 `delivery throughSeq must precede its marker`，会话于是从列表里消失。beta4 修正了这个问题，并把“对话消失”本身变成可修复的场景。

- 会话头不再被当成第 1 条事件：头不写 `seq`，事件 `seq` 从 0 开始连续编号（DSH 要求 `seq` 等于事件位置）
- 投递记录 `session-log-deepseek/delivery-accepted` 的 `throughSeq` 按旧→新 seq 映射重写，并保证早于标记自身
- 重写日志时 zstd 帧带校验和，和 DSH 自己的写法一致
- 复验改用 DSH 的真实规则：会话头、`seq` 连续、`throughSeq`、引用序号、`developer/message` 的 turn/step
- 帧解析改为按帧结构遍历，不再在压缩数据里搜索魔数

## 现在能修哪些问题

- 会话打不开、从列表里消失（seq 断号、重复、整体偏移；投递记录错误；引用序号越界）
- 消息顺序错乱（`seq` 与事件位置不一致）
- `developer/message` 的 turn/step 缺失或非正数

修复前会自动生成 `.bak-时间` 备份；修复后按 DSH 的规则复验，失败不会覆盖原日志。用户、助手和工具消息的内容不做修改。

## 从备份恢复

修复工具里新增了「从备份恢复」：下拉框列出当前会话目录下的 `.bak-时间` 备份（显示时间、大小、事件数），选中后一键回滚。

- 恢复前会把当前日志另存为新的 `.bak-时间`，所以恢复本身也可以撤回
- 恢复只接受同一会话目录里的备份，不会跨目录复制
- 选中 DSH 中的同一个会话后，先「检查这个会话」再「从备份恢复」；恢复完重启 DSH 即可看到内容

## 运行

1. 双击 `DSH外部工具-1.2.0-beta4.exe`。
2. 程序需要管理员权限，Windows 会弹 UAC，请允许。
3. 左侧进入「修复工具」，点「会话打不开 / 对话消失 / 顺序错乱」。
4. 选择工作区和会话，先点「检查这个会话」；确认问题后点「修复并备份」。
5. 修完重启 DSH，会话应重新出现在列表里。

如果系统拦截单文件解压，可双击 `启动-1.2.0-beta4.cmd`，它会把解压目录放在程序旁边。

## 注意

- 这是 beta4，只做本地测试包，没有发布到 GitHub 或 npm。
- 修复会重写 `seq` 编号和投递记录，属破坏性操作，请保留自动备份；建议先退出 DSH 再修复。
- 日志末尾有写入中断的 zstd 帧时会拒绝修复：先让 DSH 打开一次该会话完成尾部恢复，再修复。
- 仍不处理磁盘损坏、凭据、插件依赖或 DSH 进程问题。

## 文件

- `DSH外部工具-1.2.0-beta4.exe`：主程序
- `启动-1.2.0-beta4.cmd`：备用启动器
- `LICENSE-MIT.txt`、`dotnet-LICENSE.txt`、`dotnet-ThirdPartyNotices.txt`：许可与第三方声明

## Release notes (English)

DSH External Tools 1.2.0 beta4 — Windows single-file build on self-contained .NET 8. Local test build, not published to GitHub or npm.

beta3's conversation repair wrote logs that violated DSH's V4 validation (`format v4 event N is not dense`, `delivery throughSeq must precede its marker`), so DSH rejected the session and it vanished from the list. beta4 fixes this and makes "conversation disappeared" repairable.

- The session header is no longer treated as event 0; the header carries no `seq` and events are densely numbered from 0
- `delivery-accepted` `throughSeq` is remapped to the new seq and stays before its own marker
- Rewritten zstd frames carry a checksum, matching DSH
- Verification applies DSH's real rules: header, dense seq, throughSeq, seq references, positive developer turn/step
- Frame parsing walks the frame structure instead of searching for magic bytes

Repair now covers conversations that will not open or disappeared from the list (seq gaps/duplicates/offsets, delivery markers, out-of-range references), out-of-order events, and invalid developer turn/step. A `.bak-<time>` backup is written first, the rewritten log is re-validated before replacing the original, and message content is never modified.

Restore from backup: the Repair Tools page lists the `.bak-<time>` copies next to the session (time, size, event count) and rolls back in one click. The current log is saved as another `.bak-<time>` first, so the restore itself can be undone; only backups inside the same session directory are accepted.
