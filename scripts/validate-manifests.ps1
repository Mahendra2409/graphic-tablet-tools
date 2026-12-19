. "$PSScriptRoot\common.ps1"
$catalog = Get-Content -LiteralPath "$Repo\README.md" -Raw -Encoding UTF8
$tools = @(Get-ToolManifest)
$ids = @{}
$outputs = @{}
$suite = Read-Manifest "$ToolsRoot\suite.json"
if (!$tools.Count -or $suite.version -notmatch '^\d+\.\d+\.\d+$' -or
    !$catalog.Contains("onenote-suite-v$($suite.version)-setup.exe") -or
    !$catalog.Contains("onenote-suite-v$($suite.version).zip")) { throw 'Check suite version and tool count' }

foreach ($m in $tools) {
    $dir = Join-Path $ToolsRoot $m.slug
    if ($ids.ContainsKey($m.id)) { throw "Duplicate ID $($m.id)" }
    $ids[$m.id] = $m
    $guide = Get-Content -LiteralPath "$dir\README.md" -Raw -Encoding UTF8
    $log = Get-Content -LiteralPath "$dir\CHANGELOG.md" -Raw -Encoding UTF8
    # Public labels may differ from the stable release and executable names.
    $intro = [regex]::Match($guide, '^# <img [^>]+> (?<label>[^\r\n]+)\r?\n\r?\n(?<result>[^\r\n]+)')
    $label = $intro.Groups['label'].Value
    $result = $intro.Groups['result'].Value
    $files = @($m.outputs | ForEach-Object { $_.Replace('/','\') })
    $target = $files[0]
    $fileCell = ([char]96).ToString() + $target + [char]96
    if ($files.Count -gt 1) { $fileCell += ' through ' + [char]96 + $files[-1] + [char]96 }
    $row = "[$label](tools/onenote/$($m.slug)/README.md) | $result | $fileCell | [ZIP v$($m.version)]"
    $package = "$($m.id)-v$($m.version).zip"
    if (!$m.name -or !$m.summary -or !$intro.Success -or !$catalog.Contains($row) -or
        !$catalog.Contains($package) -or !$guide.Contains("C:\GraphicTabletTools\OneNote\$target") -or
        !$guide.Contains("**$($m.name)**") -or !$guide.Contains($m.summary) -or !$guide.Contains("($($m.build.sources[0]))") -or
        !$guide.Contains("$($m.id)-v$($m.version).zip") -or !$log.Contains("## $($m.version)")) {
        throw "Manifest, guide, catalog or changelog mismatch for $($m.id)"
    }
    [xml]$art = Get-Content -LiteralPath "$dir\assets\illustration.svg" -Raw -Encoding UTF8
    if ($art.svg.title -cne $label) { throw "Mismatched illustration title for $($m.id)" }
    foreach ($inputFile in ($m.build.sources + $m.build.defaults + $m.build.iconCss)) {
        if ($inputFile -and !(Test-Path -LiteralPath (Join-Path $dir $inputFile) -PathType Leaf)) {
            throw "Missing input $inputFile for $($m.id)"
        }
    }
    foreach ($module in $m.build.coreModules) {
        if ($module -notmatch '^[a-z0-9]+\.cs$' -or !(Test-Path -LiteralPath "$ToolsRoot\_core\$module")) {
            throw "Unknown shared module $module"
        }
    }
    foreach ($name in (@($m.outputs) + $m.defaults)) {
        if (!$name) { continue }
        if ($outputs.ContainsKey($name)) { throw "Duplicate output $name" }
        if ((Split-Path -Leaf $name) -match '^\d+ ') { throw "Legacy prefix on $name" }
        $outputs[$name] = $m.id
    }
}
foreach ($i in 1..7) {
    if ($outputs[('Slots/Pen Slot {0:D2}.exe' -f $i)] -ne 'onenote-pen-slots') { throw "Missing slot $i" }
}


$configRoot = Join-Path $Repo 'configs'
$profiles = @(Get-ChildItem -LiteralPath $configRoot -Recurse -Filter profile.json -File)
$maps = @(Get-ChildItem -LiteralPath $configRoot -Recurse -Filter keymap.json -File)
if (!$profiles.Count -or $profiles.Count -ne $maps.Count) { throw 'Missing profile or keymap' }
foreach ($file in $profiles) {
    $dir = $file.DirectoryName
    $meta = Read-Manifest $file.FullName
    $model = $file.Directory.Parent.Name
    $layout = Read-Manifest "$configRoot\_layouts\$model.json"
    $map = Read-Manifest "$dir\keymap.json"
    if ($model -cne $layout.modelId -or $model -cne $meta.tabletModel -or
        $file.Directory.Name -cne $meta.profileId -or !$meta.name -or
        $meta.targetApp -ne 'onenote' -or $meta.targetProcess -ne 'ONENOTE.EXE') {
        throw "Invalid profile in $dir"
    }
    foreach ($field in 'profileId','tabletModel','targetApp') {
        if ($map.$field -cne $meta.$field) { throw "$field mismatch in $dir" }
    }
    $keys = @($layout.keys.id)
    if (!$keys.Count -or ($keys | Sort-Object -Unique).Count -ne $keys.Count -or
        (Compare-Object $keys @($map.bindings.keyId) -CaseSensitive)) { throw "Key mismatch in $dir" }
    if ($model -eq 'huion-h1060p') {
        $expected = @(1..12 | ForEach-Object { "K$_" }) + @(1..16 | ForEach-Object { "S$_" }) +
            @('P1','P2') + @(1..6 | ForEach-Object { "Q$_" })
        if (Compare-Object $expected $keys) { throw 'H1060P layout must cover all 36 controls' }
    }
    foreach ($b in $map.bindings) {
        if ($model -eq 'huion-h1060p' -and $b.keyId -match '^S([1-7])$' -and
            $b.executable -cne ('Slots/Pen Slot {0:D2}.exe' -f [int]$Matches[1])) {
            throw "Wrong Pen Slot for $($b.keyId)"
        }
        if (!$b.label -or $b.status -notin 'unknown','export-order','old-guide','verified','suggested' -or
            $b.type -notin 'unknown','shortcut','tool','driver','unassigned' -or
            ($b.type -eq 'shortcut' -and !$b.shortcut) -or
            ($b.status -eq 'verified' -and $b.type -eq 'unknown')) { throw "Invalid binding $($b.keyId)" }
        if ($b.type -eq 'tool' -or $b.toolId -or $b.executable) {
            if ($b.type -ne 'tool' -or !$b.toolId -or !$b.executable -or
                !$ids.ContainsKey($b.toolId) -or $ids[$b.toolId].outputs -cnotcontains $b.executable) {
                throw "Invalid launcher in $dir for $($b.keyId)"
            }
        }
    }
    [xml]$tablet = Get-Content -LiteralPath "$dir\tablet.svg" -Raw -Encoding UTF8
    if (!$tablet.svg.title) { throw "Missing tablet diagram title in $dir" }
}
& "$PSScriptRoot\render-tablet.ps1" -Check
Write-Host "Checked $($tools.Count) tools and $($profiles.Count) tablet profile(s)"
