## v1.3.1-beta10 — 修复授权 Toast 不显示（文本行数超限）

### 中文

**根因**
- `notify.log`：`ShowApproval error: We have reached max lines allowed (4) per toast`
- 授权 Toast 用了 4 条 `AddText`，异常被吞，Toast 没发出；12 秒后按设计交回 DSH

**修复**
- 授权 Toast 文本合并为 2 行：`需要授权：<工具>` / `原因 · N 秒内未处理将交回 DSH 窗口`
- 保留 `notify.log` / `bridge.log` 诊断

**说明**
- 版本 `1.3.1-beta10`（桥接插件同号，无接口变化）；只需换新 exe，不用重启 DSH

### English

Fixed the approval toast not showing (`max lines allowed (4) per toast`): merged the text into two lines. `1.3.1-beta10`.

### 运行要求 / Requirements

- Windows 10（1809+）/ 11，DSH 0.3.0-rc.1 及以上

### 许可 / License

MIT
