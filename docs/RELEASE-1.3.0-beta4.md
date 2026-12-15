## v1.3.0-beta4 — 修 HUD 会话下拉的配色

### 中文

beta3 里悬浮窗顶部那一行（会话下拉）显示成白底浅字的空条：WPF 默认 ComboBox 的框体是浅色的，而文字设成了浅色，所以看不见。

**修复**
- 会话下拉改为白底深字（背景 `#FFFFFF`、文字 `#111827`、灰色边框），选中会话的标题明确可见
- 下拉列表项保持白底深色

**说明**
- 只改了 HUD 控件配色，其余与 beta3 相同
- 工具箱与桥接插件版本号一致：`1.3.0-beta4`

### English

In beta3 the HUD conversation dropdown showed as a blank white strip because WPF's default ComboBox box is light while the text was set light.

**Fixed**
- The dropdown now uses dark text on a white box (`#FFFFFF` background, `#111827` text, grey border)

**Notes**
- Colour-only change; `1.3.0-beta4` for both toolbox and bridge plugin

### 运行要求 / Requirements

- Windows 10 / 11，DSH 0.3.0-rc.1 及以上
- 单文件 EXE；HUD 需要安装桥接插件
- `highestAvailable` manifest：管理员账号启动会请求 UAC

### 许可 / License

MIT。WPF / .NET 由 Microsoft 以 MIT 许可证提供。自包含单文件包含 .NET 运行时，分发时需保留 `dotnet-LICENSE.txt` 与 `dotnet-ThirdPartyNotices.txt`。本项目与 Microsoft 无隶属或官方背书关系。
