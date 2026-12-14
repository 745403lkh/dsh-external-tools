param(
    [string]$Profile = (Join-Path $env:USERPROFILE ".dsh\profiles\desktop"),
    [switch]$NoBundles
)
$ErrorActionPreference = 'Stop'
$name = 'dsh-toolbox-bridge'
$src = Split-Path -Parent $MyInvocation.MyCommand.Path
if (-not (Test-Path (Join-Path $Profile 'package.json'))) { throw "profile not found: $Profile" }

# Keep the installed copy outside the profile so a later pnpm install can link to it.
$store = Join-Path $env:LOCALAPPDATA "dsh-toolbox\bridge"
New-Item -ItemType Directory -Force -Path $store | Out-Null
foreach ($file in 'package.json', 'cordis.patch.yml', 'README.md') {
    if (Test-Path (Join-Path $src $file)) { Copy-Item (Join-Path $src $file) $store -Force }
}
if (Test-Path (Join-Path $store 'lib')) { Remove-Item (Join-Path $store 'lib') -Recurse -Force }
Copy-Item (Join-Path $src 'lib') (Join-Path $store 'lib') -Recurse -Force

# Rewrite the text files without a BOM: DSH parses package.json with JSON.parse,
# and a UTF-8 BOM from Windows PowerShell edits makes it throw.
$noBom = New-Object System.Text.UTF8Encoding($false)
Get-ChildItem $store -Recurse -File -Include *.json, *.js, *.yml | ForEach-Object {
    $text = [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8)
    [System.IO.File]::WriteAllText($_.FullName, $text, $noBom)
}

$link = Join-Path $Profile "node_modules\$name"
if (Test-Path $link) {
    $item = Get-Item $link -Force
    if ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) { cmd /c rmdir "$link" | Out-Null }
    else { Remove-Item $link -Recurse -Force }
}
New-Item -ItemType Directory -Force -Path (Split-Path $link) | Out-Null
cmd /c mklink /J "$link" "$store" | Out-Null

$pkgPath = Join-Path $Profile 'package.json'
$stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
Copy-Item $pkgPath "$pkgPath.bak-toolbox-$stamp" -Force

$json = [System.IO.File]::ReadAllText($pkgPath, [System.Text.Encoding]::UTF8) | ConvertFrom-Json
if ($null -eq $json.dependencies) { $json | Add-Member -NotePropertyName dependencies -NotePropertyValue ([pscustomobject]@{}) }
$spec = 'link:' + ($store -replace '\\', '/')
$json.dependencies | Add-Member -NotePropertyName $name -NotePropertyValue $spec -Force
if (-not $NoBundles) {
    $bundles = @($json.dsh.profile.bundles)
    if ($bundles -notcontains $name) { $json.dsh.profile.bundles = @($bundles + $name) }
}
$absolute = [System.IO.Path]::GetFullPath($pkgPath)
[System.IO.File]::WriteAllText($absolute, ($json | ConvertTo-Json -Depth 30), (New-Object System.Text.UTF8Encoding($false)))
try { [void]([System.IO.File]::ReadAllText($absolute, [System.Text.Encoding]::UTF8) | ConvertFrom-Json) } catch { Copy-Item "$pkgPath.bak-toolbox-$stamp" $pkgPath -Force; throw "package.json verification failed; restored backup" }

Write-Host "installed $name"
Write-Host "  store : $store"
Write-Host "  link  : $link"
Write-Host "profile : $pkgPath (backup: $pkgPath.bak-toolbox-$stamp)"
Write-Host "Restart DSH, then open DSH Toolbox HUD (--hud); the header shows the connected version."
