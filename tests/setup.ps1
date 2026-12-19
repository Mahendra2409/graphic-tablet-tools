param([Parameter(Mandatory)][string]$TestRoot)
. "$PSScriptRoot\..\scripts\common.ps1"
$suite = Read-Manifest "$ToolsRoot\suite.json"
$stem = "onenote-suite-v$($suite.version)"
$stage = Join-Path $TestRoot 'onenote-suite'
$setup = Join-Path $stage "$stem-setup.exe"
if ((Get-Item -LiteralPath $setup).VersionInfo.ProductVersion -ne $suite.version) { throw 'Setup version mismatch' }
if ((Get-Item -LiteralPath $setup).Length -ge (Get-Item -LiteralPath (Join-Path $stage "$stem.zip")).Length) {
    throw 'Setup should be smaller than the portable ZIP'
}
$destination = Join-Path $TestRoot 'Windows Setup test'
$manifest = Read-Manifest "$TestRoot\unpacked-onenote-suite\install.json"
$names = @($manifest.psobject.Properties.Name)

function Invoke-SetupTest([string]$Exe, [string]$Folder, [int]$Expected) {
    $info = [Diagnostics.ProcessStartInfo]::new($Exe, ('--install-to "{0}"' -f $Folder))
    $info.UseShellExecute = $false
    $info.CreateNoWindow = $true
    $proc = [Diagnostics.Process]::Start($info)
    try {
        if (!$proc.WaitForExit(20000) -or $proc.ExitCode -ne $Expected) {
            throw "Setup returned $($proc.ExitCode), expected $Expected"
        }
    } finally { $proc.Dispose() }
}

function Assert-SetupFiles {
    foreach ($name in $names) {
        $path = Join-Path $destination $name
        if ((Get-FileHash -LiteralPath $path).Hash -ne $manifest.$name) { throw "Setup installed the wrong $name" }
    }
    if (@(Get-ChildItem -LiteralPath $destination -File -Recurse -Force).Count -ne $names.Count) {
        throw 'Setup left extra files'
    }
}

Invoke-SetupTest $setup $destination 0
Assert-SetupFiles
$pair = Join-Path $destination 'Pair.txt'
'2 5' | Set-Content -LiteralPath $pair -Encoding ASCII
$manifest.'Pair.txt' = (Get-FileHash -LiteralPath $pair).Hash
$first = Join-Path $destination 'Eraser.exe'
'previous launcher' | Set-Content -LiteralPath $first -Encoding ASCII
$locked = [IO.File]::OpenRead((Join-Path $destination 'Zoom 100.exe'))
try {
    Invoke-SetupTest $setup $destination 1
    if ((Get-Content -LiteralPath $first) -ne 'previous launcher') { throw 'Failed upgrade lost the previous launcher' }
} finally { $locked.Dispose() }
Invoke-SetupTest $setup $destination 0
Assert-SetupFiles

# Damage the embedded ZIP without changing the compiled hash or executable headers.
$bytes = [IO.File]::ReadAllBytes($setup)
$payload = [IO.File]::ReadAllBytes((Join-Path $OutDir 'generated\SetupPayload.zip'))
$encoding = [Text.Encoding]::GetEncoding(28591)
$offset = $encoding.GetString($bytes).IndexOf($encoding.GetString($payload), [StringComparison]::Ordinal)
if ($offset -lt 0) { throw 'Setup payload does not match the generated ZIP' }
$bytes[$offset + 75] = $bytes[$offset + 75] -bxor 1
$damaged = Join-Path $TestRoot 'DamagedSetup.exe'
[IO.File]::WriteAllBytes($damaged, $bytes)
Invoke-SetupTest $damaged "$TestRoot\rejected" 1
if (Test-Path -LiteralPath "$TestRoot\rejected") { throw 'Damaged Setup wrote to the destination' }
Write-Host 'Windows Setup passed fresh installation, locked-file rollback, upgrade, settings and corruption checks'
