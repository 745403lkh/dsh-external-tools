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
| 1.3.1-beta10 | `dsh-toolbox-1.3.1-beta10.exe` | 172,798,773 | `F8C5421E09547FAAD64E39B8D7B7F7FBD696E2332A29588D1A55666EE93C85C9` | 保留在 `releases/1.3.1-beta10/`（在测，修授权 Toast 行数超限） |
| 1.3.1-beta11 | `dsh-toolbox-1.3.1-beta11.exe` | 172,798,773 | `28E80C7F7BD2E99CED87AEC696317BB765129269A6DBE7631D00383163C91899` | 保留在 `releases/1.3.1-beta11/`（在测，修 Toast 按钮激活参数分号分隔解析） |
| 1.3.1-beta12 | `dsh-toolbox-1.3.1-beta12.exe` | 172,802,869 | `24E3D4D5A66CC37E7F2B61180A3862A7C35D0B855AD03705D671540903A421A8` | 保留在 `releases/1.3.1-beta12/`（在测，应用级桥接/关掉悬浮窗也能通知、HUD 卡片拆分） |
| 1.3.1-beta13 | `dsh-toolbox-1.3.1-beta13.exe` | 172,802,869 | `CBE8DBB9027C12496E12E718D196298FD534B440F9BB7F3180D8839C00EA97F8` | 保留在 `releases/1.3.1-beta13/`（在测，任意对话的授权/完成都弹通知） |
| 1.3.1-beta14 | `dsh-toolbox-1.3.1-beta14.exe` | 172,802,869 | `BC8F71BFC8D19DA0774AC9CB8579CB1F46E120163E4F92321A6F076D727701B9` | 保留在 `releases/1.3.1-beta14/`（在测，完成/授权 Toast 加会话名） |

约定 / Rules：

- 新版本发布后，把上一版留在 `releases/<上一个版本>/` 作为回滚点，再删掉更早的目录。
- 不再需要的历史版本，把它的版本号、文件名、大小和 SHA-256 加进上表后再删除。
- `releases/` 不进 git；`docs/RELEASE-<版本>.md` 与 `CHANGELOG.md` 才是仓库里的发布记录。
