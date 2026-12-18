# Resolve a tag against the manifest, then copy only its verified release assets.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Tag,
    [string]$Destination
)
. "$PSScriptRoot\common.ps1"
if ($Tag -cnotmatch '^onenote-([a-z0-9-]+)@v(\d+\.\d+\.\d+)$') { throw "Invalid release tag $Tag" }
$slug = $Matches[1]
$version = $Matches[2]
if ($slug -eq 'suite') {
    $m = Read-Manifest "$ToolsRoot\suite.json"
} else {
    $m = Get-ToolManifest $slug
}
if ($m.version -ne $version) { throw "Version mismatch for $Tag" }

$files = @("onenote-$slug-v$version.zip")
if ($slug -eq 'suite') { $files += "onenote-suite-v$version-setup.exe" }
if ($m.release.standaloneExe) { $files += $m.outputs[0] }
if (!$Destination) { $Destination = Join-Path $OutDir 'release' }
if (Test-Path -LiteralPath $Destination) { throw "Use a new release staging directory: $Destination" }
foreach ($name in $files) {
    $hash = (Get-FileHash -LiteralPath "$Packages\$name" -Algorithm SHA256).Hash
    if ((Get-Content -LiteralPath "$Packages\$name.sha256") -ne "$hash  $name") {
        throw "Checksum mismatch: $name"
    }
}
[void][IO.Directory]::CreateDirectory($Destination)
foreach ($name in $files) {
    Copy-Item -LiteralPath "$Packages\$name","$Packages\$name.sha256" -Destination $Destination
}
