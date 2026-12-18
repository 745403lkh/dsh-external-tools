## v1.3.1-beta12 — 应用级桥接（关掉悬浮窗也能通知/授权）+ 悬浮窗卡片拆分

### 中文

**改动**
- `BridgeService` 提升到应用级：只要工具箱进程在（窗口或托盘），就一直轮询桥接插件
  - 任务完成 Toast、授权 Toast（允许/拒绝）与 `/approval` 回传都由应用级处理；通知开关为关时不弹、不接管
  - 关闭悬浮窗不再停掉桥接连接；`HudPrefs` 保存后自动同步通知开关
- 总览「悬浮窗 HUD」卡片拆为两块：**左区**点开直接打开悬浮窗；**右区**齿轮 + 设置 → 悬浮窗设置页
- 左侧导航「悬浮窗 HUD」仍进设置页

**说明**
- 版本 `1.3.1-beta12`（桥接插件同号，无接口变化）

### English

App-level `BridgeService` (notifications and approvals work without the HUD window open); the HUD card is split into "open HUD" (left) and "settings" gear (right). `1.3.1-beta12`.

### 运行要求 / Requirements

- Windows 10（1809+）/ 11，DSH 0.3.0-rc.1 及以上

### 许可 / License

MIT
