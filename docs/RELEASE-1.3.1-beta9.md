## v1.3.1-beta9 — 授权 Toast 诊断日志

### 中文

**背景**
- 实测：桥接插件认领了 `approval`，12 秒无应答后 delegated 交回 DSH。认领、轮询正常；问题在 HUD 收到事件之后的 Toast 显示。

**诊断**
- HUD → `%LOCALAPPDATA%\dsh-toolbox\notify.log`：收到 approval、notifyEnabled、ShowApproval 调用与异常、Toast 激活参数、初始化
- 桥接插件 → `%LOCALAPPDATA%\dsh-toolbox\bridge.log`：approval 认领/委派原因、clientAge、租约结果

**说明**
- 版本 `1.3.1-beta9`；需重启 DSH 加载带日志的桥接插件，再触发一次授权

### English

Diagnostics for the approval toast path (`notify.log` in HUD, `bridge.log` in the bridge). `1.3.1-beta9`, restart DSH first.

### 运行要求 / Requirements

- Windows 10（1809+）/ 11，DSH 0.3.0-rc.1 及以上

### 许可 / License

MIT
