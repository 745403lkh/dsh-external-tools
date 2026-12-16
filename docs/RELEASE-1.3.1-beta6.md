## v1.3.1-beta6 — 回退普通权限；壁纸改为右键（空白处也行）

### 中文

**修复**
- `app.manifest` 改回 `highestAvailable`（撤销 beta5 的 `asInvoker`）：恢复管理员运行，启动和原有功能正常
- 删除拖图壁纸功能（`WM_DROPFILES` / 拖放注册 / `drop.log` 诊断）
- 壁纸只保留右键入口：总览页任意位置（**空白处也可以**）右键 →「选择壁纸图片…」/「移除壁纸」
- 之前只有按钮处右键才有菜单：给总览页根 Grid 设透明背景，空白区域也能命中并继承右键菜单

**说明**
- 以 1.3.1-beta4 为基础（beta5 的 asInvoker 作废）
- 工具箱与桥接插件版本一致：`1.3.1-beta6`

### English

**Fixed**
- app.manifest back to `highestAvailable` (reverts beta5's asInvoker)
- Drag-image wallpaper removed; right-click anywhere on the overview page (including blank space) → 选择壁纸图片… / 移除壁纸
- Overview root Grid got a transparent background so blank areas receive the inherited menu

**Notes**
- Based on 1.3.1-beta4; `1.3.1-beta6`

### 运行要求 / Requirements

- Windows 10 / 11，DSH 0.3.0-rc.1 及以上
- 单文件 EXE；HUD 需要安装桥接插件

### 许可 / License

MIT
