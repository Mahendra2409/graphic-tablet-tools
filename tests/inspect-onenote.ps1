# No page content is read. With -CheckView, temporarily change the ribbon tab only.
param([switch]$CheckView)
$ErrorActionPreference = 'Stop'
if ($PSVersionTable.PSEdition -ne 'Desktop') { throw 'Use Windows PowerShell 5.1 for this Framework probe.' }
. "$PSScriptRoot\..\scripts\common.ps1"
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes
[void][Reflection.Assembly]::LoadFile((Join-Path $BuildRoot 'Pen Menu.exe'))
$process = Get-Process ONENOTE | Where-Object { $_.MainWindowHandle -ne 0 } | Select-Object -First 1
if (!$process) { throw 'Open the OneNote desktop window before running the probe.' }
$frame = [Windows.Automation.AutomationElement]::FromHandle($process.MainWindowHandle)
$ribbon = [OneNoteRibbon]::FindMainRibbon($frame)
if (!$ribbon) { throw 'No main ribbon exposed in this mode.' }
Write-Host "OneNote $($process.FileVersion) main ribbon located"
$gallery = [OneNoteGallery]::ReadGallery($ribbon)
if ($gallery) {
    $editable = @($gallery.Entries | Where-Object { $_.Slot -gt 0 })
    Write-Host "Editable slots: $($editable.Count)"
    foreach ($kind in 'Eraser','Text Pen','Laser Pointer') {
        Write-Host "$kind found: $($null -ne $gallery.FindFixed($kind))"
    }
} else { Write-Host 'Pens gallery not exposed on current tab.' }
foreach ($id in 'TabInk','TabView','LassoSelect','SelectAndTypeMode','PanningHand','PenInsertSpace','ZoomCurrent100') {
    $cmd = [OneNoteRibbon]::LocateCommandCached($ribbon,$id)
    Write-Host "$id found: $($null -ne $cmd)"
}

if ($CheckView) {
    $draw = [OneNoteRibbon]::LocateCommandCached($ribbon, 'TabInk')
    $view = [OneNoteRibbon]::LocateCommandCached($ribbon, 'TabView')
    if (!$draw.Selection -or !$draw.IsSelected -or !$view.Selection) {
        throw 'Start with Draw selected and the normal ribbon expanded.'
    }
    try {
        $view.Selection.Select()
        for ($i=0; $i -lt 8; $i++) {
            $zoom = [OneNoteRibbon]::LocateCommandCached($ribbon, 'ZoomCurrent100')
            if ($zoom) { break }
            Start-Sleep -Milliseconds 25
        }
        if (!$zoom) { throw '100% button not exposed with View selected.' }
        Write-Host "View: 100% zoom found, enabled=$($zoom.IsEnabled), invokable=$($null -ne $zoom.Invoke)"
    } finally {
        if ($view.Selection.Current.IsSelected) { $draw.Selection.Select() }
        Write-Host "Draw restored: $($draw.Selection.Current.IsSelected)"
    }
}
