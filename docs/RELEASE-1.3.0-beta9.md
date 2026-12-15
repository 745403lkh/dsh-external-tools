## v1.3.0-beta9 — 悬浮窗全屏按钮 + 可调整的快捷键

### 中文

**新增**
- 悬浮窗头部「全屏」按钮（全屏后显示「还原」）；全屏时禁用拖边缩放，按钮仍可见可点
- 设置窗口新增「悬浮窗快捷键」：8 个快捷键（修饰键 + 按键下拉），改完立即生效，存 `hud.json` 的 `Hotkeys`

默认快捷键：
| 功能 | 快捷键 |
|---|---|
| 显示 / 隐藏悬浮窗 | Ctrl+Alt+H |
| 全屏 / 还原 | Ctrl+Alt+F |
| 切换点击穿透 | Ctrl+Alt+T |
| 切换会话 | Ctrl+Alt+S |
| 字号放大 / 缩小 | Ctrl+Alt+= / Ctrl+Alt+- |
| 更不透明 / 更透明 | Ctrl+Alt+] / Ctrl+Alt+[ |

**说明**
- 版本 `1.3.0-beta9`（工具箱 + 桥接插件同号）；桥接插件接口无变化
- 设置窗口现在可滚动

### English

**Added**
- HUD header "全屏" button (turns into "还原"); edge-resizing is disabled while maximized
- Settings → "悬浮窗快捷键": 8 hotkeys with modifier and key dropdowns; saved as `Hotkeys` in `hud.json`

Defaults: toggle Ctrl+Alt+H, fullscreen Ctrl+Alt+F, click-through Ctrl+Alt+T, switch session Ctrl+Alt+S, font +/- Ctrl+Alt+= / Ctrl+Alt+-, opacity Ctrl+Alt+] / Ctrl+Alt+[

**Notes**
- `1.3.0-beta9`, no bridge interface change

### 运行要求 / Requirements

- Windows 10 / 11，DSH 0.3.0-rc.1 及以上
- 单文件 EXE；HUD 需要安装桥接插件

### 许可 / License

MIT
