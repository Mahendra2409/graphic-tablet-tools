param([switch]$Check)
. "$PSScriptRoot\common.ps1"

function Write-Label($X, $Y, $Size, $Text, $Color = '#f3f5f8', $Anchor = 'start', $Weight = '400') {
    $safe = [Security.SecurityElement]::Escape($Text)
    '<text x="{0}" y="{1}" font-size="{2}" font-weight="{3}" fill="{4}" text-anchor="{5}">{6}</text>' -f $X,$Y,$Size,$Weight,$Color,$Anchor,$safe
}

# Pure-vector icons matching authentic OneNote Draw/View ribbon glyphs & custom suite tools (24x24 centered at 0,0)
function Get-KeyIcon($Binding) {
    $id = if ($Binding.toolId) { $Binding.toolId } else { $Binding.label }
    $light = $true
    $glyph = switch ($id) {
        'onenote-eraser' {
            '<rect x="-5" y="-9.5" width="10" height="10.5" fill="#c8c6c4" stroke="#14181f" stroke-width="1.2"/>' +
            '<rect x="-5.5" y="1" width="11" height="4.8" rx="1" fill="#ffffff" stroke="#14181f" stroke-width="1.2"/>' +
            '<path d="M-4.2 5.8H4.2V7.8C4.2 9.1 3.2 10 2 10H-2C-3.2 10-4.2 9.1-4.2 7.8Z" fill="#d492d8" stroke="#14181f" stroke-width="1.2"/>'
        }
        'onenote-pen-eraser' {
            '<g transform="translate(-4.5,0) scale(0.62)"><path d="M-5-11H5V0C5 3 3 6 1.5 7.5H-1.5C-3 6-5 3-5 0Z" fill="#004f8b" stroke="#14181f" stroke-width="1.6"/><path d="M-4.5 0H4.5C3.8 3 2.5 6 1.5 7.5H-1.5C-2.5 6-3.8 3-4.5 0Z" fill="#fff" stroke="#14181f" stroke-width="1.5"/><path d="M-1.5 7.5H1.5L0 11.5Z" fill="#004f8b"/></g>' +
            '<g transform="translate(4.8,0) scale(0.62)"><rect x="-5" y="-10" width="10" height="10" fill="#c8c6c4" stroke="#14181f" stroke-width="1.6"/><rect x="-5.5" y="0" width="11" height="5" fill="#fff" stroke="#14181f" stroke-width="1.5"/><path d="M-4 5H4V8C4 9.5 3 10.5 1.5 10.5H-1.5C-3 10.5-4 9.5-4 8Z" fill="#d492d8" stroke="#14181f" stroke-width="1.5"/></g>' +
            '<path d="M-1.5-2.5H1.5M1.5 2.5H-1.5" stroke="#0084e8" stroke-width="1.5" stroke-linecap="round"/>'
        }
        'onenote-switch-pens' {
            '<g transform="translate(-4.6,0) scale(0.62)"><path d="M-5-11H5V0C5 3 3 6 1.5 7.5H-1.5C-3 6-5 3-5 0Z" fill="#004f8b" stroke="#14181f" stroke-width="1.6"/><path d="M-4.5 0H4.5C3.8 3 2.5 6 1.5 7.5H-1.5C-2.5 6-3.8 3-4.5 0Z" fill="#fff" stroke="#14181f" stroke-width="1.5"/><path d="M-1.5 7.5H1.5L0 11.5Z" fill="#004f8b"/></g>' +
            '<g transform="translate(4.6,0) scale(0.62)"><path d="M-5-11H5V0C5 3 3 6 1.5 7.5H-1.5C-3 6-5 3-5 0Z" fill="#e81123" stroke="#14181f" stroke-width="1.6"/><path d="M-4.5 0H4.5C3.8 3 2.5 6 1.5 7.5H-1.5C-2.5 6-3.8 3-4.5 0Z" fill="#fff" stroke="#14181f" stroke-width="1.5"/><path d="M-1.5 7.5H1.5L0 11.5Z" fill="#e81123"/></g>' +
            '<path d="M-1.5-2.5H1.5M1.5 2.5H-1.5" stroke="#0084e8" stroke-width="1.5" stroke-linecap="round"/>'
        }
        'onenote-pen-menu' {
            '<circle r="9.2" fill="#fff" stroke="#0054a2" stroke-width="1.1"/>' +
            '<path d="M0 0L-8-4.6A9.2 9.2 0 0 0-9.2 0Z" fill="#bfe3ff" stroke="#0084e8" stroke-width="0.9"/>' +
            '<circle r="3.9" fill="#fff" stroke="#0054a2" stroke-width="1"/>' +
            '<circle cy="-6.6" r="1.4" fill="#004f8b"/>' +
            '<circle cx="-5.7" cy="-3.3" r="1.4" fill="#ff0066"/>' +
            '<circle cx="-5.7" cy="3.3" r="1.4" fill="#facc15"/>' +
            '<circle cy="6.6" r="1.4" fill="#108881"/>' +
            '<circle cx="5.7" cy="3.3" r="1.4" fill="#e81123"/>' +
            '<circle cx="5.7" cy="-3.3" r="1.4" fill="#849398"/>' +
            '<line x1="0" y1="0" x2="-3.4" y2="-2" stroke="#0099ff" stroke-width="1.3" stroke-linecap="round"/>'
        }
        'onenote-lasso-select' {
            '<g fill="none" stroke="#2d333f" stroke-width="1.6" stroke-linecap="round">' +
            '<circle cx="-1" cy="-1.5" r="6.8" stroke-dasharray="2.4 2"/>' +
            '<circle cx="-1" cy="5.3" r="1.9"/>' +
            '<path d="M1.5 5.4Q6.8 5.2 8.8 8.8" stroke-dasharray="2.2 1.8"/>' +
            '</g>'
        }
        'onenote-panning-hand' {
            '<path d="M-4.2 9C-5.5 7-6.3 4.5-6.3 1.8V0C-6.3-1.4-4.2-1.4-4.2 0V2V-5.5C-4.2-6.9-2.2-6.9-2.2-5.5V1V-7.2C-2.2-8.6-0.2-8.6-0.2-7.2V1V-6.2C-0.2-7.6 1.8-7.6 1.8-6.2V1V-4C1.8-5.4 3.8-5.4 3.8-4V3.2C3.8 5.8 2.4 7.7 1.1 9Z" fill="#fff" stroke="#2d333f" stroke-width="1.3" stroke-linejoin="round"/>'
        }
        'onenote-select-and-type' {
            '<polygon points="-5,-8.5 -5,7 -1,3 2,9 4.6,7.8 1.6,1.8 7,1.8" fill="#fff" stroke="#1f242d" stroke-width="1.4" stroke-linejoin="round"/>'
        }
        'onenote-zoom-100' {
            '<rect x="-5.2" y="-9.2" width="10.4" height="12.2" rx="1" fill="#fff" stroke="#2d333f" stroke-width="1.2"/>' +
            '<path d="M-3-5.8H3M-3-3.1H3M-3-0.4H3" stroke="#64748b" stroke-width="1"/>' +
            '<text y="9.2" text-anchor="middle" font-size="6.8" font-weight="700" fill="#1e293b">100%</text>'
        }
        'onenote-laser-pointer' {
            '<path d="M-4.6-9.5H4.6V4C4.6 5.2 3.7 6 2.5 6H-2.5C-3.7 6-4.6 5.2-4.6 4Z" fill="#fff" stroke="#14181f" stroke-width="1.2"/>' +
            '<path d="M-4.2 3.2H4.2V4.2C4.2 5.2 3.5 5.9 2.5 5.9H-2.5C-3.5 5.9-4.2 5.2-4.2 4.2Z" fill="#e81123"/>' +
            '<circle cy="-1" r="2.2" fill="#e81123" stroke="#14181f" stroke-width="0.9"/>' +
            '<line y1="6" y2="9.2" stroke="#e81123" stroke-width="1.4"/>' +
            '<circle cy="9.6" r="1.4" fill="#e81123"/>'
        }
        'onenote-text-pen' {
            '<path d="M-5-9.5H5V-1.5C5 2.5 3.2 5.5 1.9 6.8H-1.9C-3.2 5.5-5 2.5-5-1.5Z" fill="#fff" stroke="#14181f" stroke-width="1.2"/>' +
            '<text y="1.6" text-anchor="middle" font-size="7.2" font-weight="700" fill="#14181f">A</text>' +
            '<path d="M-1.5 6.8H1.5L0 10.5Z" fill="#849398" stroke="#14181f" stroke-width="0.9"/>'
        }
        'onenote-insert-space' {
            '<line x1="-8" y1="-1.3" x2="8" y2="-1.3" stroke="#2d333f" stroke-width="1.5"/>' +
            '<line x1="-8" y1="1.3" x2="8" y2="1.3" stroke="#2d333f" stroke-width="1.5"/>' +
            '<path d="M0-3.2V-8.8M-2.8-6L0-8.8L2.8-6M0 3.2V8.8M-2.8 6L0 8.8L2.8 6" fill="none" stroke="#1884c9" stroke-width="1.4" stroke-linecap="round" stroke-linejoin="round"/>'
        }
        'Undo' {
            '<path d="M-6-6V1H1M-6 1L0-5C4.5-8.5 9-3.5 5 2L-1 8" fill="none" stroke="#2d333f" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round"/>'
        }
        'Redo' {
            '<path d="M6-6V1H-1M6 1L0-5C-4.5-8.5-9-3.5-5 2L1 8" fill="none" stroke="#2d333f" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round"/>'
        }
        'Copy' {
            '<rect x="-7" y="-8.2" width="9" height="12" rx="1" fill="#fff" stroke="#334155" stroke-width="1.3"/>' +
            '<rect x="-2" y="-3.8" width="9" height="12" rx="1" fill="#fff" stroke="#334155" stroke-width="1.3"/>' +
            '<path d="M0.3 0.2H4.7M0.3 3H4.7M0.3 5.8H4.7" stroke="#64748b" stroke-width="1"/>'
        }
        'Paste' {
            '<rect x="-6.5" y="-6.2" width="11.5" height="14" rx="1.2" fill="#f6c465" stroke="#b96d00" stroke-width="1.2"/>' +
            '<rect x="-3.4" y="-8.4" width="5.3" height="3.2" rx="1" fill="#cbd5e1" stroke="#475569" stroke-width="1"/>' +
            '<rect x="0.2" y="-1" width="7" height="9.2" rx="1" fill="#fff" stroke="#334155" stroke-width="1.2"/>'
        }
        'Quick Menu' {
            $light = $false
            '<rect x="-7.5" y="-5" width="4.2" height="4.2" rx="1" fill="#3a4252"/>' +
            '<rect x="-2.1" y="-5" width="4.2" height="4.2" rx="1" fill="#0099ff"/>' +
            '<rect x="3.3" y="-5" width="4.2" height="4.2" rx="1" fill="#3a4252"/>' +
            '<rect x="-7.5" y="0.8" width="4.2" height="4.2" rx="1" fill="#3a4252"/>' +
            '<rect x="-2.1" y="0.8" width="4.2" height="4.2" rx="1" fill="#3a4252"/>' +
            '<rect x="3.3" y="0.8" width="4.2" height="4.2" rx="1" fill="#3a4252"/>'
        }
        'Right click' {
            $light = $false
            '<rect x="-5.4" y="-8.2" width="10.8" height="16.4" rx="5.2" fill="#20252e" stroke="#94a3b8" stroke-width="1.3"/>' +
            '<path d="M0-7.5H0.4A4.6 4.6 0 0 1 4.7-3V-1H0Z" fill="#0099ff"/>' +
            '<path d="M0-8V-1M-5.2-1H5.2" stroke="#94a3b8" stroke-width="1.2"/>'
        }
        default { $null }
    }
    if (!$glyph) { return $null }
    @{ Bg = $(if ($light) { '#f7f8fa' } else { '#111318' }); Border = $(if ($light) { '#d3d8e2' } else { '#2c323d' }); Svg = $glyph }
}

$profiles = Get-ChildItem -LiteralPath "$Repo\configs" -File -Recurse -Filter 'profile.json'
foreach ($file in $profiles) {
    $dir = $file.DirectoryName
    $meta = Read-Manifest $file.FullName
    $model = $file.Directory.Parent.Name
    $layout = Read-Manifest "$Repo\configs\_layouts\$model.json"
    $map = Read-Manifest "$dir\keymap.json"
    $verified = @($map.bindings | Where-Object status -ne 'verified').Count -eq 0
    $banner = if ($verified) { 'VERIFIED POSITIONS' } else { 'UNVERIFIED POSITIONS' }
    $menu = if (!($map.bindings | Where-Object { $_.keyId -like 'Q*' -and $_.status -ne 'verified' })) { 'Driver assignments' } else { 'Earlier layout shown for comparison' }
    $pen = if (!($map.bindings | Where-Object { $_.keyId -like 'P*' -and $_.status -ne 'verified' })) { 'Driver assignments' } else { 'Earlier guide only' }
    $soft = 'SOFT KEYS  ·  NUMBER = EDITABLE SLOT  ·  - = UNASSIGNED'
    if (@($map.bindings | Where-Object status -ne 'suggested').Count -eq 0) {
        $banner = 'EXAMPLE LAYOUT (SUGGESTED)'
        $menu = 'Suggested Huion Quick Menu tiles'
        $pen = 'Suggested barrel buttons'
        $soft = 'SOFT KEYS  ·  NUMBER = EDITABLE SLOT  ·  - = UNASSIGNED'
    }
    $svg = @(
        '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {0} {1}" font-family="Segoe UI, Inter, sans-serif">' -f $layout.width,$layout.height
        "<title>$([Security.SecurityElement]::Escape($meta.name)) - $banner</title>"
        '<defs><pattern id="dg" width="20" height="20" patternUnits="userSpaceOnUse"><circle cx="1" cy="1" r="1" fill="#ffffff" fill-opacity="0.045"/></pattern></defs>'
        '<rect x="0.5" y="0.5" width="{0}" height="{1}" rx="20" fill="#0b0d11" stroke="#222732"/>' -f ($layout.width - 1),($layout.height - 1)
        '<rect x="1" y="1" width="{0}" height="{1}" rx="20" fill="url(#dg)"/>' -f ($layout.width - 2),($layout.height - 2)
        '<rect x="34" y="29" width="10" height="10" rx="2.5" fill="#0099ff"/>'
        (Write-Label 54 41 24 $layout.model '#f3f5f8' 'start' '700')
        '<rect x="814" y="22" width="272" height="26" rx="13" fill="#181d26" stroke="#2d3545"/>'
        (Write-Label 950 39 11 "$($meta.targetApp.ToUpperInvariant())  ·  $banner" '#9fb0c7' 'middle' '700')
        '<rect x="24" y="82" width="1072" height="493" rx="20" fill="#12151c" stroke="#2a3140"/>'
        '<rect x="342" y="130" width="734" height="418" rx="14" fill="#0b0d11" stroke="#232833"/>'
        (Write-Label 45 124 12.5 'PRESS KEYS' '#8e9bae' 'start' '700')
        (Write-Label 358 117 12.5 $soft '#8e9bae' 'start' '700')
        (Write-Label 709 286 19 'Huion Quick Menu' '#f3f5f8' 'middle' '700')
        (Write-Label 709 310 13 $menu '#8e9bae' 'middle' '500')
        '<rect x="474" y="497" width="12" height="12" rx="3" fill="#101e2e" stroke="#0099ff" stroke-width="1.5"/>'
        (Write-Label 493 507 12.5 'OneNote Suite (.exe)' '#cbd5e1' 'start' '600')
        '<rect x="650" y="497" width="12" height="12" rx="3" fill="#181d26" stroke="#3a4354" stroke-width="1.2"/>'
        (Write-Label 669 507 12.5 'Shortcut / Driver / Unassigned' '#94a3b8' 'start' '500')
        '<path d="M71 645l54-14h260a14 14 0 0 1 0 28H125z" fill="#1d222c" stroke="#475569" stroke-width="1.4"/>'
        '<path d="M71 645l54-14v28z" fill="#64748b"/>'
        '<rect x="163" y="638" width="92" height="14" rx="7" fill="#334155"/>'
        '<path d="M209 638v14" stroke="#0b0d11" stroke-width="3"/>'
        (Write-Label 442 606 11.5 'UPPER BARREL BUTTON' '#8e9bae' 'start' '700')
        (Write-Label 642 606 11.5 'NEAR THE NIB' '#8e9bae' 'start' '700')
        (Write-Label 855 649 13.5 $pen '#8e9bae' 'start' '500')
        foreach ($key in $layout.keys) {
            $b = @($map.bindings | Where-Object keyId -eq $key.id)
            if ($b.Count -ne 1) { throw "Expected one binding for $($key.id)" }
            $binding = $b[0]
            $isTool = [bool]$binding.toolId
            $stroke = if ($isTool) { '#0099ff' } else { '#2e3645' }
            $fill = if ($isTool) { '#101e2e' } else { '#161b24' }
            $sw = if ($isTool) { '1.4' } else { '1' }
            '<rect x="{0}" y="{1}" width="{2}" height="{3}" rx="9" fill="{4}" stroke="{5}" stroke-width="{6}"/>' -f $key.x,$key.y,$key.width,$key.height,$fill,$stroke,$sw
            $icon = if ($key.group -ne 'soft-keys') { Get-KeyIcon $binding } else { $null }
            if ($icon) {
                $box = if ($key.group -eq 'quick-menu') { 34 } else { 30 }
                $ix = $key.x + 9
                $iy = $key.y + [math]::Floor(($key.height - $box) / 2)
                $icx = $ix + ($box / 2.0)
                $icy = $iy + ($box / 2.0)
                '<rect x="{0}" y="{1}" width="{2}" height="{2}" rx="7" fill="{3}" stroke="{4}" stroke-width="1"/>' -f $ix,$iy,$box,$icon.Bg,$icon.Border
                '<g transform="translate({0},{1})">{2}</g>' -f $icx,$icy,$icon.Svg
                $tx = $ix + $box + 8
                $midY = $key.y + [math]::Floor($key.height / 2)
                $idColor = if ($isTool) { '#6cc4ff' } else { '#8e9bae' }
                Write-Label $tx ($midY - 6) 10.5 $key.id $idColor 'start' '700'
                $lblSize = if ($binding.label.Length -ge 10) { 12.0 } else { 13.5 }
                Write-Label $tx ($midY + 12) $lblSize $binding.label '#f3f5f8' 'start' '600'
            } else {
                $cx = $key.x + [math]::Floor($key.width / 2)
                $idColor = if ($isTool) { '#6cc4ff' } else { '#64748b' }
                $lblColor = if ($isTool) { '#f3f5f8' } else { '#525d70' }
                Write-Label $cx ($key.y + 18) 11 $key.id $idColor 'middle' '700'
                Write-Label $cx ($key.y + 40) 16 $binding.label $lblColor 'middle' '700'
            }
        }
        '</svg>'
    )
    $path = Join-Path $dir 'tablet.svg'
    $text = ($svg -join "`n") + "`n"
    if ($Check) {
        if ([IO.File]::ReadAllText($path).Replace("`r`n","`n") -cne $text) { throw 'Run scripts/render-tablet.ps1 to refresh tablet.svg' }
    } else {
        [IO.File]::WriteAllText($path, $text)
    }

}
