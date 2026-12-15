## v1.3.0-beta10 — 悬浮窗外观个性化：字体颜色 / 背景颜色 / 文字深浅

### 中文

**新增**
- 设置 →「悬浮窗外观」：
  - 字体颜色：预设色板（浅灰、白、浅蓝、浅绿、浅黄、粉、橙、紫），也可直接输入 `#RRGGBB`
  - 背景颜色：预设色板（深蓝、黑、深紫、深绿、深灰、深棕、藏青、紫），也可直接输入 `#RRGGBB`
  - 文字深浅：20–100% 滑杆，按比例把文字颜色与背景混合（100% = 原色，越低越淡）
- 改动立即生效，存 `hud.json` 的 `TextColor` / `BackgroundColor` / `TextDepth`
- 默认 `#E5E7EB` / `#111827` / 100

**说明**
- 版本 `1.3.0-beta10`（工具箱 + 桥接插件同号）；桥接插件接口无变化

### English

**Added**
- Settings → "悬浮窗外观": text colour and background colour presets or `#RRGGBB` input, plus a 20–100% text-depth slider blending the text toward the background
- Applied live; saved as `TextColor` / `BackgroundColor` / `TextDepth`
- Defaults unchanged

**Notes**
- `1.3.0-beta10`, no bridge interface change

### 运行要求 / Requirements

- Windows 10 / 11，DSH 0.3.0-rc.1 及以上
- 单文件 EXE；HUD 需要安装桥接插件

### 许可 / License

MIT
