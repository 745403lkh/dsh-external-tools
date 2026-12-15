## v1.3.0-beta8 — 悬浮窗内容详细度

### 中文

**新增**
- 「设置」里加了「悬浮窗内容详细度」下拉：
  - **简洁** — 只看对话（你 / AI）
  - **标准** — 加思考与工具名
  - **详细** — 加工具参数与结果（默认）
- 改完已打开的悬浮窗立即重绘；偏好保存在 `hud.json` 的 `Detail`

**说明**
- 版本 `1.3.0-beta8`（工具箱 + 桥接插件同号）；桥接插件接口无变化

### English

**Added**
- Settings → "悬浮窗内容详细度" dropdown: 简洁 (chat only), 标准 (+ thinking, tool names), 详细 (+ tool arguments, results, default)
- An open HUD redraws immediately; saved as `Detail` in `hud.json`

**Notes**
- `1.3.0-beta8`, no bridge interface change

### 运行要求 / Requirements

- Windows 10 / 11，DSH 0.3.0-rc.1 及以上
- 单文件 EXE；HUD 需要安装桥接插件

### 许可 / License

MIT
