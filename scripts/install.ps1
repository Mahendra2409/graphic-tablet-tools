[CmdletBinding()]
param(
    [ValidateSet('onenote')][string]$App = 'onenote',
    [string]$OutDir,
    [Parameter(Mandatory, ParameterSetName='All')][switch]$All,
    [Parameter(Mandatory, ParameterSetName='Tool')][ValidateNotNullOrEmpty()][string]$Tool,
    [string]$Destination
)
. "$PSScriptRoot\common.ps1" -App $App -OutDir $OutDir
if ($Destination) { $InstallRoot = $Destination }
$selected = @(Get-ToolManifest $Tool)
foreach ($m in $selected) { Assert-BuiltTool $m }
$files = @($selected | ForEach-Object { $_.outputs + $_.defaults })
& "$PSScriptRoot\install-files.ps1" -Source $BuildRoot -Destination $InstallRoot -Files $files
