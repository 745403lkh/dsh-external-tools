## v1.3.1-beta7 — Windows 原生 Toast 通知 + 最小化到托盘 + 退出按钮

### 中文

**通知**
- 任务完成 / 点击穿透提示改为 **Windows 原生 Toast**（WinRT，`CommunityToolkit.WinUI.Notifications` 7.1.2），左侧图标用工具箱的 `app-256.png`
- 点击 Toast 回到 DSH；删除自制 ToastWindow
- 目标框架 `net8.0-windows10.0.19041.0`，新增 NuGet 依赖 `CommunityToolkit.WinUI.Notifications 7.1.2`

**托盘 / 退出**
- 右上角 × 现在 **最小化到托盘**（后台继续接收通知），托盘菜单：打开主窗口 / 显示·隐藏悬浮窗 / 切换点击穿透 / 退出；双击托盘恢复
- 左侧「设置」下面新增 **「退出」** 按钮真正退出
- 托盘图标由主窗口统一管理（HUD 不再重复建；`--hud` 独立启动例外）

**说明**
- 版本 `1.3.1-beta7`（桥接插件同号，无接口变化）

### English

**Notifications**
- Completion / click-through tips are now Windows native WinRT Toasts (`CommunityToolkit.WinUI.Notifications` 7.1.2) with the app icon; clicking focuses DSH; ToastWindow removed

**Tray / Exit**
- × minimizes to tray (keeps running for notifications); tray menu has open main window / HUD toggle / click-through / exit
- New 退出 button under Settings really exits

**Notes**
- `1.3.1-beta7`

### 运行要求 / Requirements

- Windows 10（1809+）/ 11，DSH 0.3.0-rc.1 及以上
- 单文件 EXE；HUD 需要安装桥接插件

### 许可 / License

MIT。包含 CommunityToolkit.WinUI.Notifications（MIT）。
