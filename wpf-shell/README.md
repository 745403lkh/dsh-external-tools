# WPF 1.0.1 beta4 shell

This is the next-version WPF shell. It keeps the existing WinForms modules and hosts
their views through `WindowsFormsHost`; no business logic is duplicated.

The project references its own copy of `src-exe` under this folder so it can be built
independently of the 1.0.0 WinForms root.

Build:

```powershell
dotnet build WpfFunctional.csproj -c Release -p:Platform=x64
```

Publish the single EXE:

```powershell
dotnet publish WpfFunctional.csproj -c Release -r win-x64 --self-contained true `
  -p:Platform=x64 -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

The application manifest uses `highestAvailable`, matching the original app's
administrator behavior.

License: MIT. Keep `LICENSE-MIT.txt`, `dotnet-LICENSE.txt` and
`dotnet-ThirdPartyNotices.txt` with distributed self-contained builds.
