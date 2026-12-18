param([ValidateSet('onenote')][string]$App = 'onenote', [string]$OutDir)
$ErrorActionPreference = 'Stop'
$App = $App.ToLowerInvariant()
$Repo = Split-Path -Parent $PSScriptRoot
if (!$OutDir) { $OutDir = Join-Path $Repo 'dist' }
$OutDir = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutDir)
$ToolsRoot = Join-Path $Repo "tools\$App"
$BuildRoot = Join-Path $OutDir 'OneNote'
$InstallRoot = & "$PSScriptRoot\install-files.ps1" -GetDefault
$Packages = Join-Path $OutDir 'packages'
$Framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'

function Read-Manifest($Path) {
    Get-Content -LiteralPath $Path -Raw -Encoding UTF8 | ConvertFrom-Json
}

function Get-ToolManifest([string]$Tool) {
    $dirs = Get-ChildItem -LiteralPath $ToolsRoot -Directory |
        Where-Object { $_.Name -ne '_core' -and (!$Tool -or $_.Name -eq $Tool) }
    if (!$dirs) { throw "Unknown tool: $Tool" }
    foreach ($dir in $dirs) {
        $m = Read-Manifest (Join-Path $dir.FullName 'tool.json')
        $b = $m.build
        if ($m.app -cne $App -or $m.slug -cne $dir.Name -or $m.slug -cnotmatch '^[a-z0-9-]+$' -or
            $m.id -cne "$App-$($m.slug)" -or $m.slug -eq 'suite' -or
            $m.version -notmatch '^\d+\.\d+\.\d+$' -or $b.compiler -ne 'csc' -or
            $b.mainClass -cnotmatch '^[A-Za-z][A-Za-z0-9]*$' -or !$b.sources -or
            !$b.coreModules -or !$b.references -or !$b.outputs) { throw "Invalid manifest in $dir" }

        foreach ($file in $b.sources) {
            if ($file -cnotmatch '^src/[A-Za-z0-9]+\.cs$') { throw "Invalid source $file" }
        }
        foreach ($file in $b.coreModules) {
            if ($file -cnotmatch '^[A-Za-z0-9]+\.cs$') { throw "Invalid shared source $file" }
        }
        foreach ($file in $b.references) {
            if ($file -cnotmatch '^(WPF\\)?[A-Za-z0-9.]+\.dll$') { throw "Invalid reference $file" }
        }
        if ($b.iconCss -and $b.iconCss -cnotmatch '^src/[A-Za-z0-9]+\.css$') { throw "Invalid CSS in $dir" }
        # Canonical relative paths are shared by build, ZIP, profile and installer.
        $outputs = foreach ($out in $b.outputs) {
            if ($out.exe -cnotmatch '^[A-Za-z0-9 -]+\.exe$' -or
                ($out.subdir -and $out.subdir -cnotmatch '^[A-Za-z0-9-]+$')) { throw "Invalid output in $dir" }
            if ($out.subdir) { "$($out.subdir)/$($out.exe)" } else { $out.exe }
        }
        $defaults = foreach ($file in $b.defaults) {
            if ($file -cnotmatch '^defaults/[A-Za-z0-9 -]+\.txt$') { throw "Invalid default: $file" }
            Split-Path -Leaf $file
        }
        if ($m.release.standaloneExe -and ($b.outputs.Count -ne 1 -or $defaults)) {
            throw "$($m.id) requires a ZIP"
        }
        $m | Add-Member -NotePropertyName outputs -NotePropertyValue @($outputs)
        $m | Add-Member -NotePropertyName defaults -NotePropertyValue @($defaults | Where-Object { $_ })
        $m
    }
}

function Get-CompilerReferences($Manifest) {
    foreach ($file in $Manifest.build.references) { "/reference:$Framework\$file" }
}

function Assert-BuiltTool($Manifest) {
    foreach ($name in $Manifest.outputs) {
        $file = Get-Item -LiteralPath (Join-Path $BuildRoot $name)
        if ($file.VersionInfo.ProductVersion -ne $Manifest.version -or
            $file.VersionInfo.ProductName -ne $Manifest.id) {
            throw "Rebuild $name before installing or packaging."
        }
    }
    foreach ($name in $Manifest.defaults) {
        if (!(Test-Path -LiteralPath (Join-Path $BuildRoot $name))) { throw "Missing $name" }
    }
}
