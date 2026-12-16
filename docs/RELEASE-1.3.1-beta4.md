## v1.3.1-beta4 — 拖图诊断 + 右键选择壁纸兜底

### 中文

**改动**
- 拖放注册在 `Loaded` 后再做一次，并补进程级 `ChangeWindowMessageFilter`
- 写 `%LOCALAPPDATA%\dsh-toolbox\drop.log`：API 返回值、`WM_DROPFILES` 收到次数与路径、异常
- 主页右键新增 **「选择壁纸图片…」**（文件选择框）兜底

**说明**
- 版本 `1.3.1-beta4`（桥接插件同号，无接口变化）
- 如果拖图还不行，右键「选择壁纸图片…」也能设壁纸；`drop.log` 留着给我看诊断

### English

**Changed**
- Re-register drop target on `Loaded`, plus `ChangeWindowMessageFilter`
- Log to `drop.log`
- Right-click **选择壁纸图片…** fallback

**Notes**
- `1.3.1-beta4`

### 运行要求 / Requirements

- Windows 10 / 11，DSH 0.3.0-rc.1 及以上
- 单文件 EXE；HUD 需要安装桥接插件

### 许可 / License

MIT
