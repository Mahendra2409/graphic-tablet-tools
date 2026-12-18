# Also shipped as Install.ps1 in each release ZIP.
[CmdletBinding()]
param(
    [string]$Destination = 'C:\GraphicTabletTools\OneNote',
    [string]$Source = $PSScriptRoot,
    [string[]]$Files,
    [switch]$GetDefault
)
$ErrorActionPreference = 'Stop'
if ($GetDefault) { return $Destination }

# Releases carry a list of files and hashes. Source builds pass validated manifest paths.
$manifest = $null
if (!$Files) {
    $manifest = Get-Content -LiteralPath (Join-Path $Source 'install.json') -Raw -Encoding UTF8 | ConvertFrom-Json
    $Files = @($manifest.PSObject.Properties.Name)
}
if (!$Files) { throw 'Empty installation list' }
$Destination = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Destination)
if ([IO.Path]::GetFullPath($Source).TrimEnd('\') -eq $Destination.TrimEnd('\')) {
    throw 'Extract the archive into a separate folder before installing.'
}
foreach ($name in $Files) {
    if ($name -cnotmatch '^(?:[A-Za-z0-9-]+/)?[A-Za-z0-9 -]+\.(exe|txt)$') { throw "Invalid file name: $name" }
    $path = Join-Path $Source $name
    if (!(Test-Path -LiteralPath $path -PathType Leaf)) { throw "Missing file: $name" }
    if ($manifest -and (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $manifest.$name) {
        throw "Checksum mismatch: $name"
    }
}
foreach ($name in $Files) {
    $target = Join-Path $Destination $name
    if ($name.EndsWith('.txt') -and (Test-Path -LiteralPath $target)) { continue }
    [void][IO.Directory]::CreateDirectory((Split-Path -Parent $target))
    Copy-Item -LiteralPath (Join-Path $Source $name) -Destination $target -Force
}
Write-Host "Installed launchers in $Destination"
