## v1.3.0-beta7 — 设置窗口精简，悬浮窗单实例

### 中文

**改动**
- 「设置」窗口去掉底部的「打开悬浮窗」「关闭」按钮（用标题栏关闭设置窗口；在主窗口左侧用「悬浮窗 HUD」打开）
- 悬浮窗改为单实例：主窗口按钮、`--hud` 等入口都复用同一个窗口，重复点击只会激活已有的悬浮窗
- 关闭悬浮窗后再次点击会新建一个

**说明**
- 版本 `1.3.0-beta7`（工具箱 + 桥接插件同号），桥接插件接口无变化

### English

**Changed**
- Settings window: bottom "打开悬浮窗"/"关闭" buttons removed
- HUD is single-instance via `HudWindow.ShowOrActivate()`; repeated clicks activate the existing window
- Closing then clicking again creates a new HUD

**Notes**
- `1.3.0-beta7`, no bridge interface change

### 运行要求 / Requirements

- Windows 10 / 11，DSH 0.3.0-rc.1 及以上
- 单文件 EXE；HUD 需要安装桥接插件

### 许可 / License

MIT
