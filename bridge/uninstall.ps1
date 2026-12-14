param(
    [string]$Profile = (Join-Path $env:USERPROFILE ".dsh\profiles\desktop")
)
$ErrorActionPreference = 'Stop'
$name = 'dsh-toolbox-bridge'
$link = Join-Path $Profile "node_modules\$name"
if (Test-Path $link) {
    $item = Get-Item $link -Force
    if ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) { cmd /c rmdir "$link" | Out-Null }
    else { Remove-Item $link -Recurse -Force }
}
$pkgPath = Join-Path $Profile 'package.json'
if (Test-Path $pkgPath) {
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
    Copy-Item $pkgPath "$pkgPath.bak-toolbox-uninstall-$stamp" -Force
    $json = [System.IO.File]::ReadAllText($pkgPath, [System.Text.Encoding]::UTF8) | ConvertFrom-Json
    if ($json.dependencies -and $json.dependencies.PSObject.Properties.Name.Contains($name)) {
        $json.dependencies.PSObject.Properties.Remove($name)
    }
    $json.dsh.profile.bundles = @(@($json.dsh.profile.bundles) | Where-Object { $_ -ne $name })
    [System.IO.File]::WriteAllText([System.IO.Path]::GetFullPath($pkgPath), ($json | ConvertTo-Json -Depth 30), (New-Object System.Text.UTF8Encoding($false)))
}
Write-Host "removed $name from $Profile; restart DSH."
