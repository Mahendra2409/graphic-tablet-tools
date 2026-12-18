[CmdletBinding()]
param(
    [switch]$Package,
    [ValidateSet('onenote')][string]$App = 'onenote',
    [string]$OutDir,
    [Parameter(Mandatory, ParameterSetName='All')][switch]$All,
    [Parameter(Mandatory, ParameterSetName='Tool')][ValidateNotNullOrEmpty()][string]$Tool
)
. "$PSScriptRoot\common.ps1" -App $App -OutDir $OutDir
$protectedRoots = @($InstallRoot, "$Repo\Programs\OneNote", "$Repo\OneNote")
if ([IO.Path]::GetFullPath($BuildRoot).TrimEnd('\') -in $protectedRoots) {
    throw 'Choose a separate build directory. Use install.ps1 to preserve local settings.'
}
$generated = Join-Path $OutDir 'generated'
[void][IO.Directory]::CreateDirectory($generated)
[void][IO.Directory]::CreateDirectory($BuildRoot)

# Translate the CSS polygons into GDI+ points once, at build time.
function Convert-PenIcons($Path) {
    $css = Get-Content -Raw -LiteralPath $Path
    $shapes = foreach ($rule in [regex]::Matches($css, '\.nib\.([a-z]+)\s*\{([^}]+)\}')) {
        $kind = $rule.Groups[1].Value
        $layers = foreach ($layer in 'outline','ink','metal') {
            $polygon = [regex]::Match($rule.Groups[2].Value, "--$layer\s*:\s*polygon\(([^)]+)\)").Groups[1].Value
            $points = foreach ($pair in $polygon.Split(',')) {
                if ($pair -notmatch '^\s*(\d+)px\s+(\d+)px\s*$') { throw "Invalid $kind $layer point" }
                "new Point($($Matches[1]),$($Matches[2]))"
            }
            if ($points.Count -lt 3) { throw "Incomplete $kind $layer" }
            "new Point[] { $($points -join ',') }"
        }
        "internal static readonly Point[][] $kind = { $($layers -join ',') };"
    }
    "using System.Drawing; internal static class PenIcons { $shapes }"
}

foreach ($m in Get-ToolManifest $Tool) {
    $dir = Join-Path $ToolsRoot $m.slug
    $info = Join-Path $generated "$($m.id).cs"
    @(
        'using System.Reflection;'
        ('[assembly: AssemblyProduct("{0}")]' -f $m.id)
        ('[assembly: AssemblyTitle("{0}")]' -f $m.name)
        ('[assembly: AssemblyVersion("{0}.0")]' -f $m.version)
        ('[assembly: AssemblyFileVersion("{0}.0")]' -f $m.version)
        ('[assembly: AssemblyInformationalVersion("{0}")]' -f $m.version)
    ) | Set-Content -LiteralPath $info -Encoding UTF8
    $sources = @($info)
    foreach ($file in $m.build.sources) { $sources += Join-Path $dir $file }
    foreach ($module in $m.build.coreModules) { $sources += Join-Path $ToolsRoot "_core\$module" }
    if ($m.slug -eq 'tablet-doctor') {
        # Embed the expected launchers even when building Doctor alone.
        $catalog = Join-Path $generated 'DoctorCatalog.cs'
        $suiteVersion = (Read-Manifest "$ToolsRoot\suite.json").version
        if ($suiteVersion -notmatch '^\d+\.\d+\.\d+$') { throw 'Invalid suite version' }
        @(
            'internal static class DoctorCatalog {'
            ('    internal const string Root = @"{0}";' -f $InstallRoot)
            ('    internal const string Suite = "{0}";' -f $suiteVersion)
            '    internal static readonly Launcher[] Launchers = {'
            foreach ($toolManifest in Get-ToolManifest) {
                if ($toolManifest.id -eq $m.id) { continue }
                foreach ($name in $toolManifest.outputs) {
                    '        new Launcher("{0}", "{1}", "{2}"),' -f $name, $toolManifest.id, $toolManifest.version
                }
            }
            '    };'
            '}'
        ) | Set-Content -LiteralPath $catalog -Encoding UTF8
        $sources += $catalog
    }
    if ($m.build.iconCss) {
        $icons = Join-Path $generated 'PenIcons.cs'
        Convert-PenIcons (Join-Path $dir $m.build.iconCss) | Set-Content -LiteralPath $icons -Encoding ASCII
        $sources += $icons
    }

    $refs = Get-CompilerReferences $m
    $first = Join-Path $BuildRoot $m.outputs[0]
    [void][IO.Directory]::CreateDirectory((Split-Path -Parent $first))
    & "$Framework\csc.exe" /nologo /noconfig /warnaserror+ /target:winexe "/main:$($m.build.mainClass)" /optimize+ /platform:anycpu "/out:$first" @refs @sources
    if ($LASTEXITCODE -ne 0) { throw "Compilation failed for $($m.id)" }
    foreach ($name in ($m.outputs | Select-Object -Skip 1)) {
        [void][IO.Directory]::CreateDirectory((Split-Path -Parent (Join-Path $BuildRoot $name)))
        Copy-Item -LiteralPath $first -Destination (Join-Path $BuildRoot $name) -Force
    }
    foreach ($name in $m.defaults) {
        Copy-Item -LiteralPath (Join-Path $dir "defaults\$name") -Destination $BuildRoot -Force
    }
    Assert-BuiltTool $m
    Write-Host "Built $($m.id) $($m.version)"
}

if ($Package) {
    $selection = if ($All) { @{All=$true} } else { @{Tool=$Tool} }
    & "$PSScriptRoot\package.ps1" -App $App -OutDir $OutDir @selection
}
