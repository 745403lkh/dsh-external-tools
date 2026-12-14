param(
    [string]$Profile = (Join-Path $env:USERPROFILE ".dsh\profiles\desktop"),
    [switch]$NoBundles
)
$ErrorActionPreference = 'Stop'
$name = 'dsh-toolbox-bridge'
$src = Split-Path -Parent $MyInvocation.MyCommand.Path
if (-not (Test-Path (Join-Path $Profile 'package.json'))) { throw "profile not found: $Profile" }

$dst = Join-Path $Profile "node_modules\$name"
New-Item -ItemType Directory -Force -Path $dst | Out-Null
Copy-Item (Join-Path $src 'package.json') $dst -Force
Copy-Item (Join-Path $src 'cordis.patch.yml') $dst -Force
if (Test-Path (Join-Path $src 'README.md')) { Copy-Item (Join-Path $src 'README.md') $dst -Force }
Copy-Item (Join-Path $src 'lib') (Join-Path $dst 'lib') -Recurse -Force

$pkgPath = Join-Path $Profile 'package.json'
$stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
Copy-Item $pkgPath "$pkgPath.bak-toolbox-$stamp" -Force

$json = Get-Content $pkgPath -Raw -Encoding UTF8 | ConvertFrom-Json
if ($null -eq $json.dependencies) { $json | Add-Member -NotePropertyName dependencies -NotePropertyValue ([pscustomobject]@{}) }
if (-not $json.dependencies.PSObject.Properties.Name.Contains($name)) {
    $json.dependencies | Add-Member -NotePropertyName $name -NotePropertyValue ("link:" + ($dst -replace '\\', '/'))
}
if (-not $NoBundles) {
    $bundles = @($json.dsh.profile.bundles)
    if ($bundles -notcontains $name) { $json.dsh.profile.bundles = @($bundles + $name) }
}
$json | ConvertTo-Json -Depth 30 | Set-Content $pkgPath -Encoding UTF8

Write-Host "installed $name -> $dst"
Write-Host "profile updated: $pkgPath (backup: $pkgPath.bak-toolbox-$stamp)"
Write-Host "restart DSH, then open DSH 工具箱 HUD (--hud) and look for '已连接' in the HUD header."
