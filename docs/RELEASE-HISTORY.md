# 发行物存档 / Release ledger

工作区里只保留最近的安装包（当前稳定版，必要时再加一份回滚版），见 `releases/<版本>/`（已被 `.gitignore` 忽略）。
README 与 RELEASING 里不再提的旧包，按下面的清单清理；需要找回时用对应 tag 重新构建，或核对这些 SHA-256。

Only the latest stable (and a rollback version when needed) is kept on disk in `releases/<version>/` (git-ignored).
Old packages removed from the workspace are listed below with their hashes, so a rebuild from the matching tag can be verified.

| 版本 / Version | 文件 / File | 大小 / Size | SHA-256 | 状态 / Status |
| --- | --- | --- | --- | --- |
| 1.0.1 | `DSH工具箱-1.0.1.exe` | 146,865,165 | `83C453C0F68BB683B11A555017FA335D853042C7830A087BA3658C719DE62695` | 已发布（tag `v1.0.1`），本地副本已清理 |
| 1.1.0-beta1 | `DSH工具箱-1.1.0-beta1.exe` | 146,897,492 | `003D81AAD0BBB31F66A46DF844043E08AF460DAEBDFD3FCAB03F75D046E43959` | 本地测试包，已被 1.1.0 取代 |
| 1.1.0-beta2 | `DSH工具箱-1.1.0-beta2.exe` | 146,897,492 | `499CB740CF23318FA9A11A1321C31BB4E121AE4A91BE7AAFF7FDC355D806BB6F` | 本地测试包，已被 1.1.0 取代 |
| 1.1.0 | `dsh-external-tools-1.1.0.exe` | 146,897,492 | `2533BC3D479ECCD600C6131DA1DB60DE5CEA3733B6D21C476D68E97DF556F4A5` | 保留在 `releases/1.1.0/`（回滚用） |
| 1.2.0-beta3 | `DSH工具箱-1.2.0-beta3.exe` | 147,328,616 | `43A338897462328F77C93847EB7FC8877D2FDCCC780A7ACC0B26D7EC6AE12D6F` | 测试版，会话修复会写坏日志，已清理 |
| 1.2.0-beta4 | `DSH工具箱-1.2.0-beta4.exe` | 147,340,904 | `9FD1A21FBC3344763DA037A3A830F7F27D9E21A37701F9FCE49398EE61FAFAC4` | 测试版，已由 1.2.0 取代并清理 |
| 1.2.0-beta5 | `DSH工具箱-1.2.0-beta5.exe` | 147,340,904 | `69F8D260140DC6180D4D96625FA8B915FD73D8D66C455767B54F7CC0741969C3` | 测试版，已由 1.2.0 取代并清理 |
| 1.2.0 | `dsh-external-tools-1.2.0.exe` | 147,340,892 | `BD6A4C2D3A0023B1D4B0DB60C828FBD5FA956B4AB9A74A0D047330C8500DE901` | 保留在 `releases/1.2.0/`，已发布到 GitHub（`v1.2.0`） |
| 1.3.0-beta1 | `dsh-toolbox-1.3.0-beta1.exe` | 147,369,576 | `6312AA4214570A7233F958C6036F0A5DE565CE05D4A15E806BCE2D0D30AC173D` | 保留在 `releases/1.3.0-beta1/`（在测，含桥接插件 `bridge/`） |
| 1.3.0-beta2 | `dsh-toolbox-1.3.0-beta2.exe` | 147,373,672 | `5880A85EFD75F5DA5FE6D4B3D5870172D5B2110318B784F9FA66DFDB977B07BE` | 保留在 `releases/1.3.0-beta2/`（在测，修 BOM 安装问题） |
| 1.3.0-beta3 | `dsh-toolbox-1.3.0-beta3.exe` | 147,381,864 | `F5240540157B2E9B60ABB5D40586413E509A6ED79C463AB62E187DA36FA38E9F` | 保留在 `releases/1.3.0-beta3/`（在测，会话切换/状态胶囊/通知开关） |
| 1.3.0-beta4 | `dsh-toolbox-1.3.0-beta4.exe` | 147,381,864 | `C0979D6BDF2244F9D6EC8DB3A6700FCB26739EA7B2B661CD7E622E286C0E186D` | 保留在 `releases/1.3.0-beta4/`（在测，修 HUD 会话下拉配色） |
| 1.3.0-beta5 | `dsh-toolbox-1.3.0-beta5.exe` | 147,385,960 | `E32F1887E3919E425B3E28ABAD04A85B824BE47C4C90EB820AC57D81F40F2A08` | 保留在 `releases/1.3.0-beta5/`（在测，设置界面/可调大小与透明度/复用会话选择器） |
| 1.3.0-beta6 | `dsh-toolbox-1.3.0-beta6.exe` | 147,390,056 | `AD2A8557D5157F98476CDE8AC48545950FAD79E815B53D3AB4E8E5D83C0E3AB0` | 保留在 `releases/1.3.0-beta6/`（在测，思考过程/操作过程/窗口缩放） |
| 1.3.0-beta7 | `dsh-toolbox-1.3.0-beta7.exe` | 147,390,056 | `08B5E5BEADB4E3E88474420F78DB42DBD7F54EA7419DF193ACBC08D15A3B9EA7` | 保留在 `releases/1.3.0-beta7/`（在测，设置窗口精简/悬浮窗单实例） |
| 1.3.0-beta8 | `dsh-toolbox-1.3.0-beta8.exe` | 147,390,056 | `39D2D2F4FFFD0B2EBC10500BD747555F9763DB758AA32F0C96B9C00C18C898AD` | 保留在 `releases/1.3.0-beta8/`（在测，悬浮窗内容详细度） |
| 1.3.0-beta9 | `dsh-toolbox-1.3.0-beta9.exe` | 147,398,248 | `19911C1D1A73EFA7920CC254E74283A61F1F20CE983FFAB867B97DD5B87C72A4` | 保留在 `releases/1.3.0-beta9/`（在测，全屏按钮/可调快捷键） |
| 1.3.0-beta10 | `dsh-toolbox-1.3.0-beta10.exe` | 147,402,346 | `600E8E6F69AE8550142280501E96A92A90C7CFB0B1A89F8E5D7670B188C29A85` | 保留在 `releases/1.3.0-beta10/`（在测，字体颜色/背景颜色/文字深浅） |
| 1.3.0-beta11 | `dsh-toolbox-1.3.0-beta11.exe` | 147,406,442 | `97F0E93F22E3DA6809E5A680FF33D50B4484FCD79C2244ECE199EA92E5A5A03B` | 保留在 `releases/1.3.0-beta11/`（在测，通知修复+美化/固定文字自适应/透明背景/带名字色板） |
| 1.3.0 | `dsh-toolbox-1.3.0.exe` | 147,410,524 | `C396D11504E6BD75D8177DB0A2F230041401FBE861499A5D2D636219D138AAD9` | 保留在 `releases/1.3.0/`（正式版，含 `dsh-toolbox-bridge-1.3.0.tgz`） |
| 1.3.1-beta1 | `dsh-toolbox-1.3.1-beta1.exe` | 147,414,632 | `CCF5BA69CEA3D26589DB79256239767716C799ECF203FD2040405043945FD497` | 保留在 `releases/1.3.1-beta1/`（在测，悬浮窗搬进工具区/拖图壁纸彩蛋） |
| 1.3.1-beta2 | `dsh-toolbox-1.3.1-beta2.exe` | 147,414,632 | `19DEF9984DEEC870E987122414048431F0F63FE469449D6AD0310E67667C3ABF` | 保留在 `releases/1.3.1-beta2/`（在测，语言与关于收进设置） |
| 1.3.1-beta3 | `dsh-toolbox-1.3.1-beta3.exe` | 147,418,728 | `C6519FA30F5E0E62F093D9C5B9005217A69DCD3F2272E6A46796B1E4C36D2AD6` | 保留在 `releases/1.3.1-beta3/`（在测，补回悬浮窗侧栏入口/设置按钮，修管理员窗口拖图） |
| 1.3.1-beta4 | `dsh-toolbox-1.3.1-beta4.exe` | 147,418,728 | `894B4D9CA97CFF05F71FCC69D51CC0453418D958C36AB91FF97109634F342175` | 保留在 `releases/1.3.1-beta4/`（在测，拖图诊断 + 右键选择壁纸兜底） |
| 1.3.1-beta5 | `dsh-toolbox-1.3.1-beta5.exe` | 147,418,728 | `709CE4D47BE5075308644AE479EE9207562493EDCD4F9301EBEF85B43650A318` | 保留在 `releases/1.3.1-beta5/`（在测，asInvoker 修复拖图） |
| 1.3.1-beta6 | `dsh-toolbox-1.3.1-beta6.exe` | 147,418,728 | `2B77A37F232E6521DE13F6C8B9E17A758F424D154854FBAAE52ED87C33EB13A8` | 保留在 `releases/1.3.1-beta6/`（在测，回退普通权限，壁纸仅右键且空白处可右键） |
| 1.3.1-beta7 | `dsh-toolbox-1.3.1-beta7.exe` | 172,798,771 | `FBDDE3F3F0A4F588FF10B2E3DDC5BE68DFC66F44EBCE0E558C0D0E78482478B2` | 保留在 `releases/1.3.1-beta7/`（在测，WinRT 原生 Toast/最小化到托盘/退出按钮） |
| 1.3.1-beta8 | `dsh-toolbox-1.3.1-beta8.exe` | 172,798,771 | `2FF63B65ED37837EE557F39B114684A4A276EE3B7303C7C6AACE36881D226047` | 保留在 `releases/1.3.1-beta8/`（在测，授权改为原生 Toast 带允许/拒绝按钮） |
| 1.3.1-beta9 | `dsh-toolbox-1.3.1-beta9.exe` | 172,798,771 | `E3D27572B63E9E2C7FB1BAAF3F15457128B6D9DDFFBF8D5878D4EAF9280E7165` | 保留在 `releases/1.3.1-beta9/`（在测，授权 Toast 诊断日志） |

约定 / Rules：

- 新版本发布后，把上一版留在 `releases/<上一个版本>/` 作为回滚点，再删掉更早的目录。
- 不再需要的历史版本，把它的版本号、文件名、大小和 SHA-256 加进上表后再删除。
- `releases/` 不进 git；`docs/RELEASE-<版本>.md` 与 `CHANGELOG.md` 才是仓库里的发布记录。
