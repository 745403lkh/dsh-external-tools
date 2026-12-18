## v1.3.1-beta11 — 修复 Toast 的「允许 / 拒绝」按钮点击没回传

### 中文

**根因**
- `notify.log`：Toast 显示了，点击也到了：`toast activated arg=action=allow;id=…`
- 参数是分号 `;` 分隔，旧解析只按 `&` 拆 → 认不出 `allow` → 当作普通点击只激活 DSH，没有调 `/approval` → 12 秒后 delegated

**修复**
- `OnToastActivated` 同时接受 `&` 和 `;`；「允许 / 拒绝」→ allowed-once / rejected
- 仅 HUD 侧改动；不用重启 DSH，换新 exe 即可

**说明**
- 版本 `1.3.1-beta11`

### English

Fixed the toast button click not reaching `/approval`: arguments are `;` separated, now both `&` and `;` accepted. `1.3.1-beta11`.

### 运行要求 / Requirements

- Windows 10（1809+）/ 11，DSH 0.3.0-rc.1 及以上

### 许可 / License

MIT
