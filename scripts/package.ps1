[CmdletBinding()]
param(
    [ValidateSet('onenote')][string]$App = 'onenote',
    [string]$OutDir,
    [Parameter(Mandatory, ParameterSetName='All')][switch]$All,
    [Parameter(Mandatory, ParameterSetName='Tool')][ValidateNotNullOrEmpty()][string]$Tool
)
. "$PSScriptRoot\common.ps1" -App $App -OutDir $OutDir
Add-Type -AssemblyName System.IO.Compression,System.IO.Compression.FileSystem
[void][IO.Directory]::CreateDirectory($Packages)

function Write-Checksum($Path) {
    $hash = (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash.ToLowerInvariant()
    "$hash  $([IO.Path]::GetFileName($Path))" | Set-Content -LiteralPath "$Path.sha256" -Encoding ASCII
}

function Write-ToolArchive($Id, $Version, $Members) {
    if ($Version -notmatch '^\d+\.\d+\.\d+$') { throw "Invalid version for $Id" }
    $stem = "$Id-v$Version"
    $versions = [ordered]@{}
    $files = [ordered]@{}
    $archive = Join-Path $Packages "$stem.zip"
    $stream = [IO.File]::Create($archive)
    try {
        $zip = [IO.Compression.ZipArchive]::new($stream, [IO.Compression.ZipArchiveMode]::Create)
        try {
            foreach ($m in $Members) {
                $versions[$m.id] = $m.version
                # Keep relative paths, and never package old files from the output directory.
                foreach ($name in ($m.outputs + $m.defaults)) {
                    $path = Join-Path $BuildRoot $name
                    $files[$name] = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
                    [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $path, $name)
                }
            }
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, "$PSScriptRoot\install-files.ps1", 'Install.ps1')
            $writer = [IO.StreamWriter]::new($zip.CreateEntry('install.json').Open())
            try { $writer.WriteLine(($files | ConvertTo-Json)) } finally { $writer.Dispose() }
            if ($Id -eq "$App-suite") {
                $entry = $zip.CreateEntry('versions.json')
                $writer = [IO.StreamWriter]::new($entry.Open())
                try {
                    $writer.WriteLine(([ordered]@{suite=$Version; tools=$versions} | ConvertTo-Json))
                } finally { $writer.Dispose() }
            }
        } finally { $zip.Dispose() }
    } finally { $stream.Dispose() }
    Write-Checksum $archive
    Write-Host "Packaged $stem.zip"
}

$selected = @(Get-ToolManifest $Tool)
foreach ($m in $selected) { Assert-BuiltTool $m }
foreach ($m in $selected) {
    Write-ToolArchive $m.id $m.version @($m)
    if ($m.release.standaloneExe) {
        $name = $m.outputs[0]
        $asset = Join-Path $Packages $name
        Copy-Item -LiteralPath (Join-Path $BuildRoot $name) -Destination $asset -Force
        Write-Checksum $asset
    }
}
if ($All) {
    $suite = Read-Manifest (Join-Path $ToolsRoot 'suite.json')
    Write-ToolArchive "$App-suite" $suite.version $selected
    # Store identical launchers once in Setup. Keep the public ZIP ready for manual extraction.
    $stem = "$App-suite-v$($suite.version)"
    $setup = Join-Path $Packages "$stem-setup.exe"
    $catalog = Join-Path $OutDir 'generated\SetupCatalog.cs'
    $payload = Join-Path $OutDir 'generated\SetupPayload.zip'
    $entriesByHash = @{}
    $setupFiles = [ordered]@{}
    $stream = [IO.File]::Create($payload)
    try {
        $zip = [IO.Compression.ZipArchive]::new($stream, [IO.Compression.ZipArchiveMode]::Create)
        try {
            foreach ($m in $selected) {
                foreach ($name in ($m.outputs + $m.defaults)) {
                    $path = Join-Path $BuildRoot $name
                    $hash = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
                    if (!$entriesByHash.ContainsKey($hash)) {
                        [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $path, $name)
                        $entriesByHash[$hash] = $name
                    }
                    $setupFiles[$name] = $entriesByHash[$hash]
                }
            }
        } finally { $zip.Dispose() }
    } finally { $stream.Dispose() }
    @(
        'using System.Collections.Generic;'
        'using System.Reflection;'
        '[assembly: AssemblyTitle("Graphic Tablet Tools Setup")]'
        '[assembly: AssemblyProduct("Graphic Tablet Tools")]'
        ('[assembly: AssemblyVersion("{0}.0")]' -f $suite.version)
        ('[assembly: AssemblyInformationalVersion("{0}")]' -f $suite.version)
        'internal static class Package {'
        ('    internal const string Version = "{0}";' -f $suite.version)
        ('    internal const string Root = @"{0}";' -f $InstallRoot)
        ('    internal const string Hash = "{0}";' -f (Get-FileHash -LiteralPath $payload).Hash)
        '    internal static readonly string[] Files = {'
        foreach ($name in $setupFiles.Keys) { '        "{0}",' -f $name }
        '    };'
        '    internal static readonly Dictionary<string, string> Aliases = new Dictionary<string, string> {'
        foreach ($name in $setupFiles.Keys) {
            if ($setupFiles[$name] -cne $name) { '        {{ "{0}", "{1}" }},' -f $name,$setupFiles[$name] }
        }
        '    };'
        '}'
    ) | Set-Content -LiteralPath $catalog -Encoding UTF8
    $refs = foreach ($lib in 'System','System.Drawing','System.Windows.Forms','System.IO.Compression') {
        "/reference:$Framework\$lib.dll"
    }
    & "$Framework\csc.exe" /nologo /noconfig /warnaserror+ /target:winexe /optimize+ /platform:anycpu @refs "/resource:$payload,suite.zip" "/out:$setup" "$Repo\setup\Setup.cs" $catalog
    if ($LASTEXITCODE -ne 0) { throw 'Setup compilation failed' }
    Write-Checksum $setup
    Write-Host "Packaged $stem-setup.exe"
}
