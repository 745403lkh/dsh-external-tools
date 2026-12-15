## v1.3.0-beta11 — 通知修复 + 美化，固定文字自适应，透明背景，带名字的色板

### 中文

**修复**
- 任务完成通知：不再依赖流式 `end` 帧（会误报/漏报）。桥接插件改为监听 `session/event` 的 `turn/end`，读取 `reason.kind`；**只有 `completed` 且是当前会话才通知**
- 点通知后 DSH 窗口比例变化：以前调用 `SW_RESTORE`（会取消最大化）。现在只对最小化的窗口恢复，否则 `SW_SHOW` + 置前
- 托盘图标改用工具箱自己的图标

**新增 / 美化**
- 用 **自定义 Toast 窗口** 代替系统旧气泡：圆角 + 阴影、应用图标、标题/正文、6 秒自动关闭、点击回到 DSH
- 授权弹窗加图标和更清爽的标题行
- 悬浮窗固定文字（标题、状态、四个按钮、提示、输入框、边框）随背景明暗自适应
- 字体/背景的预设下拉带中文名字（浅灰、白色… / 深蓝、黑色…）
- 设置新增 **透明背景** 选项

**说明**
- 版本 `1.3.0-beta11`（工具箱 + 桥接插件同号）；turn-end 事件现在带 `reason`

### English

**Fixed**
- Completion notification now comes from `session/event` `turn/end` (`reason.kind`), only `completed` for the current session
- Clicking a notification no longer resets DSH's maximized window (only restores when minimized)
- Tray icon uses the app icon

**Added**
- Custom Toast window (rounded, shadow, icon, auto-close 6 s, click focuses DSH) instead of the old balloon
- Approval popup header/icon polish
- HUD chrome text auto-contrast against the background
- Colour presets show Chinese names
- **透明背景** setting

**Notes**
- `1.3.0-beta11`; turn-end events carry `reason`

### 运行要求 / Requirements

- Windows 10 / 11，DSH 0.3.0-rc.1 及以上
- 单文件 EXE；HUD 需要安装桥接插件

### 许可 / License

MIT
