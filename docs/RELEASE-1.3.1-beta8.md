## v1.3.1-beta8 — 授权确认改为 Windows 原生 Toast（允许 / 拒绝按钮）

### 中文

**改动**
- 授权请求不再弹自绘确认条（`ApprovalPopup` 删除），改发 Windows 原生 Toast：
  - 「需要授权」+ 工具名 + 原因 + 剩余秒数
  - 按钮「允许」→ allowed-once，「拒绝」→ rejected
  - 点按钮经激活回调 → 桥接 `/approval` 回传；点正文回到 DSH
  - `approval-ended`（含超时交回）撤下 Toast
- HUD 状态栏显示「需要授权：<工具>（见系统通知）」
- 12 秒租约超时仍自动交回 DSH 桌面弹窗；通知开关不变

**说明**
- 版本 `1.3.1-beta8`（桥接插件同号，无接口变化）

### English

**Changed**
- Approvals use a native Windows Toast with 允许 / 拒绝 buttons instead of the custom ApprovalPopup (removed); tag/group removal on approval-ended; 12 s lease fallback unchanged.

**Notes**
- `1.3.1-beta8`

### 运行要求 / Requirements

- Windows 10（1809+）/ 11，DSH 0.3.0-rc.1 及以上
- 单文件 EXE；HUD 需要安装桥接插件

### 许可 / License

MIT。包含 CommunityToolkit.WinUI.Notifications（MIT）。
