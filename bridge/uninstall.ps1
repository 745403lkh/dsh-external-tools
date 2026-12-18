param(
    [string]$Profile = (Join-Path $env:USERPROFILE ".dsh\profiles\desktop")
)
$ErrorActionPreference = 'Stop'
$name = 'dsh-toolbox-bridge'
$pkgPath = Join-Path $Profile 'package.json'
if (-not (Test-Path -LiteralPath $pkgPath)) { throw "Missing: $pkgPath" }
$stamp = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [guid]::NewGuid().ToString('N')
Copy-Item $pkgPath "$pkgPath.bak-toolbox-uninstall-$stamp" -Force
$original = [IO.File]::ReadAllText($pkgPath)
$json = $original | ConvertFrom-Json
if ($json.dsh.profile.bundles -isnot [array]) { throw "Invalid profile: $pkgPath" }
$link = Join-Path $Profile "node_modules\$name"
if (Test-Path $link) {
    $item = Get-Item $link -Force
    if (-not ($item.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        throw "Existing non-link preserved: $link"
    }
}
if ($json.dependencies -and $json.dependencies.PSObject.Properties.Name.Contains($name)) {
    $json.dependencies.PSObject.Properties.Remove($name)
}
$json.dsh.profile.bundles = @(@($json.dsh.profile.bundles) | Where-Object { $_ -ne $name })
$temp = "$pkgPath.$stamp.tmp"
try {
    $output = ConvertTo-Json -InputObject $json -Depth 100 -WarningAction Stop
    [IO.File]::WriteAllText($temp, $output, (New-Object System.Text.UTF8Encoding($false)))
    $parsed = [IO.File]::ReadAllText($temp) | ConvertFrom-Json
    if ($parsed.dsh.profile.bundles -isnot [array]) { throw 'Invalid bundles array' }
    if ([IO.File]::ReadAllText($pkgPath) -cne $original) { throw 'Profile changed during operation' }
    $previous = "$link.$stamp"
    $moved = $false
    if (Test-Path -LiteralPath $link) {
        if (-not ((Get-Item -LiteralPath $link -Force).Attributes -band [IO.FileAttributes]::ReparsePoint)) {
            throw "Existing non-link preserved: $link"
        }
        [IO.Directory]::Move($link, $previous)
        $moved = $true
    }
    try {
        if ([IO.File]::ReadAllText($pkgPath) -cne $original) { throw 'Profile changed during operation' }
        [IO.File]::Replace($temp, $pkgPath, "$temp.previous")
    } catch {
        if ($moved) { [IO.Directory]::Move($previous, $link) }
        throw
    }
    if ($moved) { [IO.Directory]::Delete($previous, $false) }
    [IO.File]::Delete("$temp.previous")
} finally {
    [IO.File]::Delete($temp)
}
Write-Host "removed $name from $Profile; restart DSH."
