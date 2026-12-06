# 发布步骤 / Releasing

1. 修改版本号：
   - `src-exe/Program.cs`：`Version`、`DisplayVersion`、程序集版本
   - `WpfFunctional.csproj`：`Version`、`AssemblyVersion`、`FileVersion`
   - `package.json`
   - `Strings.zh.xaml` / `Strings.en.xaml`：标题、页脚、关于页版本
   - `README.md`、`CHANGELOG.md`、`docs/RELEASE-<version>.md`
2. 构建 WPF 单文件：
   ```powershell
   dotnet publish WpfFunctional.csproj -c Release -r win-x64 --self-contained true `
     -p:Platform=x64 -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
     -p:DebugType=None -p:Version=1.1.0 -p:FileVersion=1.1.0.0 -p:AssemblyVersion=1.1.0.0 `
     -o publish
   ```
3. 从资源管理器运行生成的 EXE，至少检查：
   - 首页、插件、安全模式、备份恢复、诊断、日志、关于能打开
   - 备份页能估算大小并生成一份配置快照
   - 中英文切换正常
4. 发布物：
   - 只上传单个 EXE，命名 `dsh-external-tools-<version>.exe`
   - 同时保留 `LICENSE-MIT.txt`、`dotnet-LICENSE.txt`、`dotnet-ThirdPartyNotices.txt`
5. GitHub Release：
   - tag：`v1.1.0`（与版本号一致）
   - 说明使用 `docs/RELEASE-1.1.0.md`，保留中文 / English 两段
   - 不要上传本地 profile、日志、备份、截图或 `.tmp-*`
6. 不提交：
   - `bin/`、`obj/`、`publish*/`、临时截图、npm 缓存
   - 本机 profile 路径或 token

## 备注

- 最终 EXE 使用 `highestAvailable` manifest：管理员账号启动会走 UAC。
- 没有安装器、服务或后台进程；删除 EXE 即卸载。
- `package.json` 当前为 `"private": true`，不发布 npm 包；GitHub Release 是唯一正式分发渠道。
