. "$PSScriptRoot\..\scripts\common.ps1"
if ($InstallRoot -cne 'C:\GraphicTabletTools\OneNote') { throw 'Unexpected install root' }
$testRoot = Join-Path $Repo 'dist\tests'
[void][IO.Directory]::CreateDirectory($testRoot)
$refs = Get-CompilerReferences (Get-ToolManifest 'pen-menu')
$testExe = Join-Path $testRoot 'Behavior.exe'
$sources = @((Get-ChildItem -LiteralPath "$ToolsRoot\_core" -Filter '*.cs').FullName)
$sources += "$Repo\dist\generated\PenIcons.cs", "$PSScriptRoot\Behavior.cs"
$sources += "$Repo\dist\generated\DoctorCatalog.cs", "$ToolsRoot\tablet-doctor\src\Diagnostics.cs"
foreach ($id in 'pen-slots','switch-pens','pen-menu') {
    $m = Get-ToolManifest $id
    $sources += Join-Path $ToolsRoot "$id\$($m.build.sources[0])"
}
& "$Framework\csc.exe" /nologo /noconfig /warnaserror+ /main:Behavior "/out:$testExe" @refs @sources
if ($LASTEXITCODE -ne 0) { throw 'Test compile failed' }
& $testExe $testRoot
if ($LASTEXITCODE -ne 0) { throw 'Behavior tests failed' }

# A single-tool build and install must work without any other outputs.
$single = Join-Path $testRoot ('single-' + [guid]::NewGuid().ToString('N'))
& "$Repo\scripts\build.ps1" -App onenote -Tool pen-slots -OutDir $single -Package
$slotPackage = Get-ToolManifest pen-slots
if (!(Test-Path -LiteralPath "$single\packages\$($slotPackage.id)-v$($slotPackage.version).zip")) {
    throw 'Single-tool packaging failed'
}
& "$Repo\scripts\install.ps1" -Tool pen-slots -OutDir $single -Destination "$single\installed"
if ((Get-ChildItem -LiteralPath "$single\installed\Slots" -File).Count -ne 7) { throw 'Slot installation mismatch' }
$expectedSlots = 1..7 | ForEach-Object { 'Pen Slot {0:D2}.exe' -f $_ }
if (Compare-Object $expectedSlots @((Get-ChildItem -LiteralPath "$single\installed\Slots" -File).Name) -CaseSensitive) {
    throw 'Expected Pen Slot 01.exe through Pen Slot 07.exe'
}
$oldSlot = Join-Path $single 'installed\Slots\Slot 01.exe'
'old assignment' | Set-Content -LiteralPath $oldSlot -Encoding ASCII
$legacy = Join-Path $single 'installed\Slot 01.exe'
'previous installation' | Set-Content -LiteralPath $legacy -Encoding ASCII
& "$Repo\scripts\install.ps1" -Tool pen-slots -OutDir $single -Destination "$single\installed"
if ((Get-Content -LiteralPath $legacy) -ne 'previous installation') { throw 'Flat slot path overwritten' }
if ((Get-Content -LiteralPath $oldSlot) -ne 'old assignment') { throw 'Legacy Pen Slot overwritten' }

$allTools = @(Get-ToolManifest)
$names = @($allTools | ForEach-Object { $_.outputs })
$launchers = @($names | Where-Object { $_ -ne 'Tablet Doctor.exe' })
if ($launchers.Count -ne 18 -or 'Tablet Doctor.exe' -notin $names) { throw 'Expected 18 launchers and Tablet Doctor' }
$sandbox = Join-Path $testRoot ('install-' + [guid]::NewGuid().ToString('N'))
& "$Repo\scripts\install.ps1" -All -Destination $sandbox
$pair = Join-Path $sandbox 'Pair.txt'
if ((Get-Content -Raw -LiteralPath $pair).Trim() -ne '1 3') { throw 'Wrong default pair' }
'2 5' | Set-Content -LiteralPath $pair -Encoding ASCII
& "$Repo\scripts\install.ps1" -Tool switch-pens -Destination $sandbox
if ((Get-Content -Raw -LiteralPath $pair).Trim() -ne '2 5') { throw 'Pair overwritten' }
$installed = Get-ChildItem -LiteralPath $sandbox -File -Recurse | ForEach-Object {
    $_.FullName.Substring($sandbox.Length+1).Replace('\','/')
}
if (Compare-Object ($names + 'Pair.txt') $installed) { throw 'Installation mismatch' }

# Run the standalone diagnostic from outside the installation. The live process
# checks depend on the host, so assert only the deterministic installation rows.
$doctor = Join-Path $single 'Tablet Doctor.exe'
Copy-Item -LiteralPath (Join-Path $Packages 'Tablet Doctor.exe') -Destination $doctor
$report = & $doctor --report --root $sandbox | Out-String
if ($report -notmatch '\[Pass\] Launchers - 18/18' -or $report -notmatch '\[Pass\] Pen Slots - 7/7' -or
    $report -notmatch '\[Pass\] Pair.txt - Switch Pens is set to slots 2 and 5' -or $report.Contains($sandbox)) {
    throw "Unexpected diagnostic report: $report"
}
if ((Get-Content -Raw -LiteralPath $pair).Trim() -ne '2 5') { throw 'Doctor changed Pair.txt' }
$partial = Join-Path $single 'installed'
Copy-Item -LiteralPath "$sandbox\Eraser.exe" -Destination "$partial\Slots\Pen Slot 01.exe" -Force
'private-invalid-setting' | Set-Content -LiteralPath "$partial\Pair.txt" -Encoding ASCII
$report = & $doctor --report --root $partial | Out-String
if ($LASTEXITCODE -ne 1 -or $report -notmatch '\[Review\] Slots/Pen Slot 01.exe - Wrong' -or
    $report -notmatch '\[Review\] Pair.txt' -or $report.Contains('private-invalid-setting')) {
    throw "Doctor missed or exposed invalid settings: $report"
}
$LASTEXITCODE = 0 # The Review result above deliberately returned 1.
Write-Host 'Portable Tablet Doctor checks passed'

# Exercise the foreground guard without interacting with an open notebook.
if (!(Get-Process -Name ONENOTE -ErrorAction SilentlyContinue)) {
    # Run the packaged hand by itself, with no project files or DLLs beside it.
    # Exercise the actual entry point under a retired name, not only the parser.
    $invalidName = Join-Path $single 'Slot 01.exe'
    Copy-Item -LiteralPath "$sandbox\Slots\Pen Slot 01.exe" -Destination $invalidName
    $proc = [Diagnostics.Process]::Start($invalidName)
    try {
        if (!$proc.WaitForExit(5000) -or $proc.ExitCode -ne 2) { throw 'Old slot filename was accepted' }
    } finally { $proc.Dispose() }
    Write-Host 'Old slot filename rejected with exit code 2'

    $portable = Join-Path $single 'Portable tools'
    [void][IO.Directory]::CreateDirectory($portable)
    Copy-Item -LiteralPath (Join-Path $Packages 'Panning Hand.exe') -Destination $portable
    foreach ($name in $launchers) {
        $launchRoot = if ($name -eq 'Panning Hand.exe') { $portable } else { $sandbox }
        $info = [Diagnostics.ProcessStartInfo]::new((Join-Path $launchRoot $name))
        $info.WorkingDirectory = $launchRoot
        $info.UseShellExecute = $false
        $info.CreateNoWindow = $true
        $proc = [Diagnostics.Process]::Start($info)
        try {
            if (!$proc.WaitForExit(5000) -or $proc.ExitCode -ne 1) { throw "Foreground guard failed: $name" }
        } finally { $proc.Dispose() }
    }
    Write-Host '18 launchers correctly declined to act outside OneNote'
} else { Write-Warning 'OneNote running. Skipping launcher execution.' }

Add-Type -AssemblyName System.IO.Compression,System.IO.Compression.FileSystem
$suite = Read-Manifest "$ToolsRoot\suite.json"
foreach ($m in ($allTools + @([pscustomobject]@{id='onenote-suite';version=$suite.version}))) {
    $path = Join-Path $Packages "$($m.id)-v$($m.version).zip"
    $hash = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
    if ((Get-Content -LiteralPath "$path.sha256") -ne "$hash  $([IO.Path]::GetFileName($path))") { throw "Bad checksum: $path" }
    if ($m.release.standaloneExe) {
        $exe = Join-Path $Packages $m.outputs[0]
        $exeHash = (Get-FileHash -LiteralPath $exe).Hash
        if ($exeHash -ne (Get-FileHash -LiteralPath (Join-Path $BuildRoot $m.outputs[0])).Hash -or
            (Get-Content -LiteralPath "$exe.sha256") -ne "$exeHash  $($m.outputs[0])") {
            throw "Invalid standalone download: $exe"
        }
    }
    $zip = [IO.Compression.ZipFile]::OpenRead($path)
    try {
        $expected = @($m.outputs) + @($m.defaults | Where-Object { $_ })
        if ($m.id -eq 'onenote-suite') {
            $expected = $names + 'Pair.txt','versions.json'
            $reader = [IO.StreamReader]::new($zip.GetEntry('versions.json').Open())
            try { $versions = $reader.ReadToEnd() | ConvertFrom-Json } finally { $reader.Dispose() }
            if ($versions.suite -ne $suite.version) { throw 'Suite version mismatch' }
            foreach ($item in $allTools) {
                if ($versions.tools.($item.id) -ne $item.version) { throw "Wrong version for $($item.id)" }
            }
        }
        if (Compare-Object ($expected + 'Install.ps1','install.json') @($zip.Entries.FullName)) { throw "Unexpected contents: $path" }
    } finally { $zip.Dispose() }

    $unpacked = Join-Path $single "unpacked-$($m.id)"
    [IO.Compression.ZipFile]::ExtractToDirectory($path, $unpacked)
    $installer = Join-Path $unpacked 'Install.ps1'
    if ((& $installer -GetDefault) -ne $InstallRoot) { throw 'Release path mismatch' }
    $target = Join-Path $single "installed-$($m.id)"
    & $installer -Destination $target
    $actual = Get-ChildItem -LiteralPath $target -File -Recurse | ForEach-Object {
        $_.FullName.Substring($target.Length+1).Replace('\','/')
    }
    if (Compare-Object @($expected | Where-Object { $_ -ne 'versions.json' }) @($actual)) { throw 'Release install mismatch' }
    foreach ($file in $actual) {
        if ((Get-FileHash -LiteralPath (Join-Path $target $file)).Hash -ne
            (Get-FileHash -LiteralPath (Join-Path $BuildRoot $file)).Hash) { throw "Wrong installed file: $file" }
    }
    if ('Pair.txt' -in $expected) {
        '2 5' | Set-Content -LiteralPath "$target\Pair.txt" -Encoding ASCII
        & $installer -Destination $target
        if ((Get-Content -LiteralPath "$target\Pair.txt") -ne '2 5') { throw 'Release overwrote Pair.txt' }
    }
    if ($m.id -eq 'onenote-suite') {
        'changed' | Set-Content -LiteralPath "$unpacked\Pair.txt" -Encoding ASCII
        try {
            & $installer -Destination "$single\invalid-package"
            throw 'Damaged package accepted'
        } catch { if ($_.Exception.Message -notlike 'Checksum mismatch*') { throw } }
        if (Test-Path -LiteralPath "$single\invalid-package") { throw 'Partial install from damaged package' }
    }

    $tag = "$($m.id)@v$($m.version)"
    $destination = Join-Path $single $m.id
    & "$Repo\scripts\stage-release.ps1" -Tag $tag -Destination $destination
    $assets = @("$($m.id)-v$($m.version).zip")
    if ($m.id -eq 'onenote-suite') { $assets += "onenote-suite-v$($suite.version)-setup.exe" }
    if ($m.release.standaloneExe) { $assets += $m.outputs[0] }
    $expectedFiles = foreach ($asset in $assets) { $asset; "$asset.sha256" }
    if (Compare-Object $expectedFiles (Get-ChildItem -LiteralPath $destination -File).Name) {
        throw "Unexpected assets for $tag"
    }
}
$rejected = $false
try {
    & "$Repo\scripts\stage-release.ps1" -Tag 'onenote-suite@v999.999.999' -Destination "$single\invalid"
} catch {
    if ($_.Exception.Message -notlike 'Version mismatch*') { throw }
    $rejected = $true
}
if (!$rejected) { throw 'Mismatched release tag was accepted' }
Write-Host 'Installation, upgrade, archives, checksums and release staging passed'
& "$PSScriptRoot\setup.ps1" -TestRoot $single
