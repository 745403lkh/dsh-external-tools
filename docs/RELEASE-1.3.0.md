## v1.3.0 — DSH 工具箱：悬浮窗 HUD、桥接插件、设置与个性化

对比 1.2.0：更名 **DSH 工具箱 / DSH Toolbox**，新增悬浮窗 HUD、桥接插件和设置界面（含通知）。工具箱与桥接插件都是 `1.3.0`。

### 中文

**主要功能**
- **悬浮窗 HUD**（半透明置顶小窗）：显示当前会话的 assistant 文本流、💭 思考过程、🔧 操作（工具名 + 参数）和 ↳ 结果；顶部显示当前会话，可切换会话（复用修复工具的 WorkspaceSessionPicker）
- **一行输入**：Enter 经桥接插件发到 DSH 当前会话
- **授权确认条**：置顶卡片，`允许 / 拒绝 / 打开 DSH`，超时自动交回 DSH 桌面弹窗
- **通知**：任务完成弹自制 Toast（圆角、阴影、应用图标、点击回到 DSH）；只有 `turn/end` 且 reason 为 `completed` 才通知
- **窗口**：可拖四边/四角调大小、全屏/还原（头部按钮或快捷键）
- **设置**（工具箱左侧「设置」）：通知开关、悬浮窗内容详细度（简洁 / 标准 / 详细）、透明度、字号、点击穿透、字体颜色、背景颜色、文字深浅、透明背景、8 个可调整快捷键
- 原有能力保留：会话日志修复、从备份恢复、全量备份、DSH 0.3.0 适配、诊断、日志分析等

**桥接插件（npm：`dsh-toolbox-bridge@1.3.0`）**
- 在 DSH 的「插件 → 安装」里输入 `dsh-toolbox-bridge` 即可安装；安装后重启 DSH
- 未安装时主窗口右上角胶囊下方提示：**在插件安装输入 dsh-toolbox-bridge 即可安装桥接插件**
- 未安装 / 未运行时点「悬浮窗 HUD」会提示 **请安装或开启桥接插件**
- 也可离线安装：`powershell -ExecutionPolicy Bypass -File .\bridge\install.ps1`

**修复**
- 安装脚本写 `package.json` 的 UTF-8 BOM 问题（会导致 DSH 重启 `JSON.parse` 报错）
- 任务完成通知误报/漏报；点通知导致 DSH 窗口比例变化；托盘图标

**说明**
- 仅 Windows 10/11；桥接插件与工具箱版本号一致
- 授权提示为置顶确认条 + Toast，不是 Windows 原生通知按钮

### English

1.3.0 stable. Toolbox and bridge are both `1.3.0`.

**Highlights**
- **HUD** overlay: assistant stream, reasoning, tool calls (name + arguments) and results; session switching (reuses WorkspaceSessionPicker); one-line input; approval card (allow / reject / open DSH); custom completion Toast; edge resize and fullscreen
- **Settings**: notifications, content detail, opacity, font size, click-through, text colour, background colour, text depth, transparent background, 8 configurable hotkeys
- **Bridge plugin** on npm as `dsh-toolbox-bridge@1.3.0`; install via DSH plugin install by entering `dsh-toolbox-bridge`
- When the bridge is missing the status capsule shows the install hint; clicking HUD says "请安装或开启桥接插件"

### 运行要求 / Requirements

- Windows 10 / 11，DSH 0.3.0-rc.1 及以上
- 单文件 EXE；HUD 需要安装桥接插件

### 许可 / License

MIT
