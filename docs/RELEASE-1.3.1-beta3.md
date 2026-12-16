## v1.3.1-beta3 — 补回左侧入口，修复管理员窗口拖图

### 中文

**修复**
- 左侧**导航列表**新增「悬浮窗 HUD」（在「重装 DSH」下方，带 hud 图标）——和其他工具一样有侧栏入口；总览的工具卡片保留
- 左侧「设置」按钮加回（在「强制写入」开关下方；beta1 误删）
- 拖图壁纸没反应：EXE 以管理员运行（`highestAvailable`），UIPI 拦截普通权限资源管理器向提权窗口的 OLE 拖放。改用 shell 的 `WM_DROPFILES`（`DragAcceptFiles` + `ChangeWindowMessageFilterEx`）+ 窗口消息钩子

**说明**
- 工具箱与桥接插件版本一致：`1.3.1-beta3`

### English

**Fixed**
- "悬浮窗 HUD" added to the left navigation list (with hud icon); tools-grid card stays
- "设置" button restored to the left sidebar
- Drag-image wallpaper now uses `WM_DROPFILES` so it works in the elevated EXE

**Notes**
- `1.3.1-beta3`

### 运行要求 / Requirements

- Windows 10 / 11，DSH 0.3.0-rc.1 及以上
- 单文件 EXE；HUD 需要安装桥接插件

### 许可 / License

MIT
