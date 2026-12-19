param([switch]$Check)
. "$PSScriptRoot\common.ps1"

function Write-Label($X, $Y, $Size, $Text, $Color = '#f3f5f8', $Anchor = 'start', $Weight = '400', $Extra = '') {
    $safe = [Security.SecurityElement]::Escape($Text)
    $attr = if ($Extra) { " $Extra" } else { '' }
    '<text x="{0}" y="{1}" font-size="{2}" font-weight="{3}" fill="{4}" text-anchor="{5}"{6}>{7}</text>' -f $X,$Y,$Size,$Weight,$Color,$Anchor,$attr,$safe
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
    @{ Bg = $(if ($light) { '#f7f8fa' } else { '#111318' }); Border = $(if ($light) { '#d3d8e2' } else { '#353d4b' }); Svg = $glyph }
}

function Get-PairedKeyPath($X, $Y, $W, $H, $IsLeft) {
    $ro = 6
    $ri = 1.5
    if ($IsLeft) {
        "M$($X + $ro) $Y H$($X + $W - $ri) Q$($X + $W) $Y $($X + $W) $($Y + $ri) V$($Y + $H - $ri) Q$($X + $W) $($Y + $H) $($X + $W - $ri) $($Y + $H) H$($X + $ro) Q$X $($Y + $H) $X $($Y + $H - $ro) V$($Y + $ro) Q$X $Y $($X + $ro) $Y Z"
    } else {
        "M$($X + $ri) $Y H$($X + $W - $ro) Q$($X + $W) $Y $($X + $W) $($Y + $ro) V$($Y + $H - $ro) Q$($X + $W) $($Y + $H) $($X + $W - $ro) $($Y + $H) H$($X + $ri) Q$X $($Y + $H) $X $($Y + $H - $ri) V$($Y + $ri) Q$X $Y $($X + $ri) $Y Z"
    }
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
    $menu = if (!($map.bindings | Where-Object { $_.keyId -like 'Q*' -and $_.status -ne 'verified' })) { 'Driver assignments · P1' } else { 'Earlier layout · P1' }
    $pen = if (!($map.bindings | Where-Object { $_.keyId -like 'P*' -and $_.status -ne 'verified' })) { 'Driver assignments' } else { 'Earlier guide only' }
    $soft = 'SOFT KEYS  ·  NUMBER = EDITABLE SLOT  ·  - = UNASSIGNED'
    if (@($map.bindings | Where-Object status -ne 'suggested').Count -eq 0) {
        $banner = 'EXAMPLE LAYOUT (SUGGESTED)'
        $menu = 'Suggested tiles · P1'
        $pen = 'Suggested barrel buttons'
        $soft = 'SOFT KEYS  ·  NUMBER = EDITABLE SLOT  ·  - = UNASSIGNED'
    }

    # Precompute lookup map for soft-key strip numbering tone
    $bindingById = @{}
    foreach ($bItem in $map.bindings) { $bindingById[$bItem.keyId] = $bItem }

    # Realistic Huion Inspiroy H1060P soft-key strip: | 1 | 2 | ... | 16 |
    $softTicks = @(
        '<line x1="346" y1="147" x2="346" y2="162" stroke="#646d7b" stroke-width="1"/>'
        foreach ($i in 1..16) {
            $leftX = 346 + (($i - 1) * 41)
            $rightX = $leftX + 41
            $cx = $leftX + 20.5
            $bSoft = $bindingById["S$i"]
            $numFill = if ($bSoft -and $bSoft.toolId) { '#9ec5e6' } else { '#5b6371' }
            Write-Label $cx 158 9 "$i" $numFill 'middle' '600'
            '<line x1="{0}" y1="147" x2="{0}" y2="162" stroke="#646d7b" stroke-width="1"/>' -f $rightX
        }
    )

    # Molded twin-key recessed troughs matching H1060P physical 6x2 layout (3 rows, center gap, 3 rows)
    $troughRows = @(148, 215, 282, 391, 458, 525)
    $troughs = foreach ($ry in $troughRows) {
        '<rect x="46" y="{0}" width="268" height="61" rx="8.5" fill="#121418" stroke="#08090c" stroke-width="1"/>' -f ($ry - 3)
        '<rect x="46.5" y="{0}" width="267" height="60" rx="8" fill="none" stroke="#ffffff" stroke-opacity="0.06" stroke-width="0.8"/>' -f ($ry - 2.5)
    }

    # Ultra-fine subtle lathe-brushed sheen on anodized slate-blue stylus tail cap (x=56..86)
    $capBrush = foreach ($bx in @(58, 60, 62, 64, 66, 68, 70, 72, 74, 76, 78, 80, 82, 84)) {
        '<line x1="{0}" y1="703" x2="{0}" y2="737" stroke="#ffffff" stroke-opacity="0.025" stroke-width="0.45"/>' -f $bx
    }

    $svg = @(
        '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {0} {1}" font-family="Segoe UI, Inter, sans-serif">' -f $layout.width,$layout.height
        "<title>$([Security.SecurityElement]::Escape($meta.name)) - $banner</title>"
        '<defs>'
        '  <pattern id="dg" width="20" height="20" patternUnits="userSpaceOnUse"><circle cx="1" cy="1" r="1" fill="#ffffff" fill-opacity="0.036"/></pattern>'
        '  <pattern id="matteGrain" width="6" height="6" patternUnits="userSpaceOnUse">'
        '    <rect width="6" height="6" fill="transparent"/>'
        '    <circle cx="1" cy="1" r="0.6" fill="#ffffff" fill-opacity="0.022"/>'
        '    <circle cx="4" cy="2" r="0.55" fill="#000000" fill-opacity="0.09"/>'
        '    <circle cx="2" cy="4.5" r="0.5" fill="#000000" fill-opacity="0.08"/>'
        '    <circle cx="5" cy="5" r="0.5" fill="#ffffff" fill-opacity="0.018"/>'
        '  </pattern>'
        '  <pattern id="loopWeave" width="3" height="8" patternUnits="userSpaceOnUse">'
        '    <rect width="3" height="8" fill="#22252b"/>'
        '    <rect x="0" y="0" width="1.15" height="8" fill="#17191e"/>'
        '    <rect x="1.15" y="0" width="1.0" height="8" fill="#2c3037"/>'
        '    <rect x="2.15" y="0" width="0.55" height="8" fill="#373c45"/>'
        '    <line x1="0" y1="3.5" x2="3" y2="3.5" stroke="#000000" stroke-opacity="0.11" stroke-width="0.5"/>'
        '    <line x1="0" y1="7.5" x2="3" y2="7.5" stroke="#ffffff" stroke-opacity="0.035" stroke-width="0.45"/>'
        '  </pattern>'
        '  <radialGradient id="studioVignette" cx="50%" cy="38%" r="65%">'
        '    <stop offset="0%" stop-color="#171d27" stop-opacity="0.55"/>'
        '    <stop offset="100%" stop-color="#0b0d11" stop-opacity="0"/>'
        '  </radialGradient>'
        '  <linearGradient id="topRail" x1="0" y1="0" x2="0" y2="1">'
        '    <stop offset="0%" stop-color="#191b20"/>'
        '    <stop offset="22%" stop-color="#292c33"/>'
        '    <stop offset="46%" stop-color="#383d46"/>'
        '    <stop offset="70%" stop-color="#282b32"/>'
        '    <stop offset="93%" stop-color="#181a1e"/>'
        '    <stop offset="100%" stop-color="#0f1114"/>'
        '  </linearGradient>'
        '  <linearGradient id="botRail" x1="0" y1="0" x2="0" y2="1">'
        '    <stop offset="0%" stop-color="#0f1114"/>'
        '    <stop offset="10%" stop-color="#1c1e23"/>'
        '    <stop offset="38%" stop-color="#2c3037"/>'
        '    <stop offset="62%" stop-color="#353a43"/>'
        '    <stop offset="86%" stop-color="#1f2228"/>'
        '    <stop offset="100%" stop-color="#14161a"/>'
        '  </linearGradient>'
        '  <linearGradient id="chassisSide" x1="0" y1="0" x2="1" y2="0">'
        '    <stop offset="0%" stop-color="#333841"/>'
        '    <stop offset="1.2%" stop-color="#1d2025"/>'
        '    <stop offset="98.8%" stop-color="#1d2025"/>'
        '    <stop offset="100%" stop-color="#343942"/>'
        '  </linearGradient>'
        '  <linearGradient id="deckGrad" x1="0.1" y1="0" x2="0.9" y2="1">'
        '    <stop offset="0%" stop-color="#25282e"/>'
        '    <stop offset="28%" stop-color="#2e3138"/>'
        '    <stop offset="52%" stop-color="#26292f"/>'
        '    <stop offset="76%" stop-color="#2f3239"/>'
        '    <stop offset="100%" stop-color="#202328"/>'
        '  </linearGradient>'
        '  <linearGradient id="activeSheen" x1="0.2" y1="0" x2="0.85" y2="1">'
        '    <stop offset="0%" stop-color="#ffffff" stop-opacity="0.025"/>'
        '    <stop offset="36%" stop-color="#000000" stop-opacity="0.05"/>'
        '    <stop offset="62%" stop-color="#ffffff" stop-opacity="0.032"/>'
        '    <stop offset="100%" stop-color="#000000" stop-opacity="0.08"/>'
        '  </linearGradient>'
        '  <linearGradient id="loopShade" x1="0" y1="0" x2="1" y2="0">'
        '    <stop offset="0%" stop-color="#060709" stop-opacity="0.8"/>'
        '    <stop offset="18%" stop-color="#000000" stop-opacity="0.25"/>'
        '    <stop offset="48%" stop-color="#ffffff" stop-opacity="0.09"/>'
        '    <stop offset="82%" stop-color="#000000" stop-opacity="0.2"/>'
        '    <stop offset="94%" stop-color="#ffffff" stop-opacity="0.07"/>'
        '    <stop offset="100%" stop-color="#050608" stop-opacity="0.72"/>'
        '  </linearGradient>'
        '  <linearGradient id="loopVert" x1="0" y1="0" x2="0" y2="1">'
        '    <stop offset="0%" stop-color="#000000" stop-opacity="0.55"/>'
        '    <stop offset="10%" stop-color="#000000" stop-opacity="0"/>'
        '    <stop offset="90%" stop-color="#000000" stop-opacity="0"/>'
        '    <stop offset="100%" stop-color="#000000" stop-opacity="0.6"/>'
        '  </linearGradient>'
        '  <linearGradient id="keyDefault" x1="0" y1="0" x2="0" y2="1">'
        '    <stop offset="0%" stop-color="#393e47"/>'
        '    <stop offset="16%" stop-color="#2b2f36"/>'
        '    <stop offset="86%" stop-color="#202329"/>'
        '    <stop offset="100%" stop-color="#191b20"/>'
        '  </linearGradient>'
        '  <linearGradient id="keyTool" x1="0" y1="0" x2="0" y2="1">'
        '    <stop offset="0%" stop-color="#313944"/>'
        '    <stop offset="16%" stop-color="#252c35"/>'
        '    <stop offset="86%" stop-color="#1c2128"/>'
        '    <stop offset="100%" stop-color="#15191f"/>'
        '  </linearGradient>'
        '  <linearGradient id="quickTile" x1="0" y1="0" x2="0" y2="1">'
        '    <stop offset="0%" stop-color="#272b32"/>'
        '    <stop offset="18%" stop-color="#1d2026"/>'
        '    <stop offset="100%" stop-color="#15171c"/>'
        '  </linearGradient>'
        '  <linearGradient id="quickFix" x1="0" y1="0" x2="0" y2="1">'
        '    <stop offset="0%" stop-color="#eceff4"/>'
        '    <stop offset="55%" stop-color="#e0e4ec"/>'
        '    <stop offset="100%" stop-color="#ced4de"/>'
        '  </linearGradient>'
        '  <linearGradient id="softTool" x1="0" y1="0" x2="0" y2="1">'
        '    <stop offset="0%" stop-color="#15324e" stop-opacity="0.84"/>'
        '    <stop offset="100%" stop-color="#0d1e30" stop-opacity="0.82"/>'
        '  </linearGradient>'
        '  <linearGradient id="penCapMetal" x1="0" y1="0" x2="0" y2="1">'
        '    <stop offset="0%" stop-color="#222731"/>'
        '    <stop offset="16%" stop-color="#4e586b"/>'
        '    <stop offset="30%" stop-color="#9ca9bf"/>'
        '    <stop offset="40%" stop-color="#c3cedf"/>'
        '    <stop offset="52%" stop-color="#707d94"/>'
        '    <stop offset="76%" stop-color="#3a4252"/>'
        '    <stop offset="100%" stop-color="#1c2028"/>'
        '  </linearGradient>'
        '  <linearGradient id="penBody" x1="0" y1="0" x2="0" y2="1">'
        '    <stop offset="0%" stop-color="#1d2025"/>'
        '    <stop offset="14%" stop-color="#2e3239"/>'
        '    <stop offset="28%" stop-color="#4b505a"/>'
        '    <stop offset="37%" stop-color="#3d424b"/>'
        '    <stop offset="62%" stop-color="#262930"/>'
        '    <stop offset="86%" stop-color="#181a1f"/>'
        '    <stop offset="96%" stop-color="#20242b"/>'
        '    <stop offset="100%" stop-color="#121418"/>'
        '  </linearGradient>'
        '  <linearGradient id="penCone" x1="0" y1="0" x2="0" y2="1">'
        '    <stop offset="0%" stop-color="#181a1f"/>'
        '    <stop offset="24%" stop-color="#373b43"/>'
        '    <stop offset="35%" stop-color="#484d56"/>'
        '    <stop offset="68%" stop-color="#23262c"/>'
        '    <stop offset="100%" stop-color="#121417"/>'
        '  </linearGradient>'
        '  <linearGradient id="penButton" x1="0" y1="0" x2="0" y2="1">'
        '    <stop offset="0%" stop-color="#23272e"/>'
        '    <stop offset="25%" stop-color="#404650"/>'
        '    <stop offset="55%" stop-color="#2f343c"/>'
        '    <stop offset="100%" stop-color="#1b1e23"/>'
        '  </linearGradient>'
        '  <linearGradient id="penButtonScoop" x1="0" y1="0" x2="1" y2="0">'
        '    <stop offset="0%" stop-color="#272b32"/>'
        '    <stop offset="30%" stop-color="#373c46"/>'
        '    <stop offset="56%" stop-color="#49505d"/>'
        '    <stop offset="78%" stop-color="#2c3038"/>'
        '    <stop offset="100%" stop-color="#23262d"/>'
        '  </linearGradient>'
        '  <linearGradient id="nibGrad" x1="0" y1="0" x2="0" y2="1">'
        '    <stop offset="0%" stop-color="#2c3038"/>'
        '    <stop offset="35%" stop-color="#616773"/>'
        '    <stop offset="65%" stop-color="#1b1e23"/>'
        '    <stop offset="100%" stop-color="#0b0d10"/>'
        '  </linearGradient>'
        '  <linearGradient id="rimTopLight" x1="0" y1="0" x2="1" y2="0">'
        '    <stop offset="0%" stop-color="#ffffff" stop-opacity="0.06"/>'
        '    <stop offset="18%" stop-color="#ffffff" stop-opacity="0.22"/>'
        '    <stop offset="50%" stop-color="#ffffff" stop-opacity="0.30"/>'
        '    <stop offset="82%" stop-color="#ffffff" stop-opacity="0.22"/>'
        '    <stop offset="100%" stop-color="#ffffff" stop-opacity="0.06"/>'
        '  </linearGradient>'
        '  <clipPath id="clipChassis"><rect x="28" y="66" width="1012" height="588" rx="18"/></clipPath>'
        '  <clipPath id="clipLoop"><path d="M1038 294H1085A4 4 0 0 1 1089 298V422A4 4 0 0 1 1085 426H1038Z"/></clipPath>'
        '  <clipPath id="clipPenCap"><path d="M58.5 703H86V737H58.5A2.5 2.5 0 0 1 56 734.5V705.5A2.5 2.5 0 0 1 58.5 703Z"/></clipPath>'
        '  <clipPath id="clipPenCone"><path d="M344 701.2L426 714.2V725.8L344 738.8Z"/></clipPath>'
        '  <filter id="tabletShadow" x="-4%" y="-5%" width="108%" height="114%">'
        '    <feDropShadow dx="0" dy="10" stdDeviation="12" flood-color="#000000" flood-opacity="0.58"/>'
        '  </filter>'
        '  <filter id="cardShadow" x="-10%" y="-18%" width="120%" height="148%">'
        '    <feDropShadow dx="0" dy="6" stdDeviation="6.5" flood-color="#000000" flood-opacity="0.52"/>'
        '  </filter>'
        '  <filter id="fixShadow" x="-12%" y="-24%" width="124%" height="164%">'
        '    <feDropShadow dx="0" dy="5" stdDeviation="5" flood-color="#000000" flood-opacity="0.46"/>'
        '  </filter>'
        '  <filter id="keyShadow" x="-6%" y="-12%" width="112%" height="132%">'
        '    <feDropShadow dx="0" dy="2" stdDeviation="1.8" flood-color="#000000" flood-opacity="0.42"/>'
        '  </filter>'
        '  <filter id="penShadow" x="-8%" y="-40%" width="116%" height="200%">'
        '    <feGaussianBlur stdDeviation="4.5"/>'
        '  </filter>'
        '</defs>'

        # Outer studio frame
        '<rect x="0.5" y="0.5" width="{0}" height="{1}" rx="20" fill="#0b0d11" stroke="#222732"/>' -f ($layout.width - 1),($layout.height - 1)
        '<rect x="1" y="1" width="{0}" height="{1}" rx="20" fill="url(#studioVignette)"/>' -f ($layout.width - 2),($layout.height - 2)
        '<rect x="1" y="1" width="{0}" height="{1}" rx="20" fill="url(#dg)"/>' -f ($layout.width - 2),($layout.height - 2)

        # Header
        '<rect x="30" y="25" width="10" height="10" rx="2.5" fill="#0099ff"/>'
        (Write-Label 50 37 22 $layout.model '#f3f5f8' 'start' '700')
        '<rect x="812" y="18" width="278" height="26" rx="13" fill="#161b24" stroke="#2d3646"/>'
        (Write-Label 951 35 10.8 "$($meta.targetApp.ToUpperInvariant())  ·  $banner" '#9fb0c7' 'middle' '700' 'letter-spacing="0.3"')

        # === HUION INSPIROY H1060P HARDWARE ASSEMBLY ===
        '<g filter="url(#tabletShadow)">'
        # Right-edge elastic woven nylon fabric pen loop (tucked cleanly under chassis flank)
        '  <g clip-path="url(#clipLoop)">'
        '    <rect x="1038" y="294" width="51" height="132" fill="url(#loopWeave)"/>'
        '    <rect x="1038" y="294" width="51" height="132" fill="url(#loopShade)"/>'
        '    <rect x="1038" y="294" width="51" height="132" fill="url(#loopVert)"/>'
        '    <rect x="1040" y="294" width="6" height="132" fill="#000000" fill-opacity="0.34"/>'
        '    <line x1="1084.5" y1="295" x2="1084.5" y2="425" stroke="#000000" stroke-opacity="0.38" stroke-width="1"/>'
        '  </g>'
        '  <path d="M1040 294H1085A4 4 0 0 1 1089 298V422A4 4 0 0 1 1085 426H1040" fill="none" stroke="#454b56" stroke-opacity="0.55" stroke-width="1"/>'
        # Main molded ABS chassis
        '  <rect x="28" y="66" width="1012" height="588" rx="18" fill="url(#chassisSide)"/>'
        '  <g clip-path="url(#clipChassis)">'
        # Top & bottom rounded cylindrical bezel rails (authentic H1060P industrial silhouette)
        '    <rect x="28" y="66" width="1012" height="42" fill="url(#topRail)"/>'
        '    <rect x="28" y="612" width="1012" height="42" fill="url(#botRail)"/>'
        # Subtle matte recessed side flanks
        '    <rect x="28" y="108" width="10" height="504" fill="#1b1e23"/>'
        '    <rect x="1030" y="108" width="10" height="504" fill="#1c1f24"/>'
        # Inner matte deck with diagonal satin sheen & fine micro-grain
        '    <rect x="38" y="108" width="992" height="504" fill="url(#deckGrad)"/>'
        '    <rect x="38" y="108" width="992" height="504" fill="url(#matteGrain)"/>'
        # Rail-to-deck inset seams (top shadow, subtle bottom bevel catchlight)
        '    <line x1="38" y1="108.5" x2="1030" y2="108.5" stroke="#0c0e11" stroke-width="1.2"/>'
        '    <line x1="38" y1="109.7" x2="1030" y2="109.7" stroke="#ffffff" stroke-opacity="0.035" stroke-width="0.8"/>'
        '    <line x1="38" y1="611.5" x2="1030" y2="611.5" stroke="#0d0f12" stroke-width="1.2"/>'
        '    <line x1="38" y1="612.8" x2="1030" y2="612.8" stroke="#ffffff" stroke-opacity="0.065" stroke-width="0.9"/>'
        # Active drawing area recessed surface
        '    <rect x="330" y="116" width="688" height="488" rx="4" fill="url(#activeSheen)" stroke="#181b20" stroke-opacity="0.8" stroke-width="1"/>'
        '    <rect x="331" y="117" width="686" height="486" rx="3" fill="none" stroke="#ffffff" stroke-opacity="0.035" stroke-width="0.8"/>'
        # Top/bottom outer specular rim catchlights
        '    <line x1="46" y1="67" x2="1022" y2="67" stroke="url(#rimTopLight)" stroke-width="1.2"/>'
        '    <line x1="46" y1="653" x2="1022" y2="653" stroke="#ffffff" stroke-opacity="0.09" stroke-width="1"/>'
        '  </g>'
        '  <rect x="28.5" y="66.5" width="1011" height="587" rx="17.5" fill="none" stroke="#424954" stroke-opacity="0.65" stroke-width="1"/>'
        '</g>'

        # Faint divider groove separating press-key zone from active drawing area
        '<line x1="322" y1="118" x2="322" y2="602" stroke="#13151a" stroke-width="1"/>'
        '<line x1="323" y1="118" x2="323" y2="602" stroke="#ffffff" stroke-opacity="0.04" stroke-width="0.8"/>'

        # Section labels etched gently onto matte deck
        (Write-Label 48 132 10.5 'PRESS KEYS' '#8b95a5' 'start' '700' 'letter-spacing="0.8"')
        (Write-Label 346 132 10.5 $soft '#8b95a5' 'start' '700' 'letter-spacing="0.6"')

        # Authentic H1060P top soft-key strip ticks: | 1 | 2 | ... | 16 |
        $softTicks

        # Authentic H1060P bottom-left and bottom-right dotted active-area corner brackets
        '<path d="M346 570V588H364" fill="none" stroke="#7d8696" stroke-width="1.35" stroke-dasharray="2.4 2.8" stroke-linecap="square"/>'
        '<path d="M984 588H1002V570" fill="none" stroke="#7d8696" stroke-width="1.35" stroke-dasharray="2.4 2.8" stroke-linecap="square"/>'

        # Twin molded physical keycap housings (6 rows with real H1060P center gap)
        $troughs

        # Floating Huion Quick Menu header eyebrow & authentic center Fix pill (matches Huion Quick Menu overlay)
        '<g transform="translate(548,266)">'
        '  <rect x="-6.8" y="-4.5" width="3.8" height="3.8" rx="0.9" fill="#5b6577"/>'
        '  <rect x="-1.9" y="-4.5" width="3.8" height="3.8" rx="0.9" fill="#0099ff"/>'
        '  <rect x="3.0" y="-4.5" width="3.8" height="3.8" rx="0.9" fill="#5b6577"/>'
        '  <rect x="-6.8" y="0.7" width="3.8" height="3.8" rx="0.9" fill="#5b6577"/>'
        '  <rect x="-1.9" y="0.7" width="3.8" height="3.8" rx="0.9" fill="#5b6577"/>'
        '  <rect x="3.0" y="0.7" width="3.8" height="3.8" rx="0.9" fill="#5b6577"/>'
        '</g>'
        (Write-Label 562 270.5 13 'Huion Quick Menu' '#eef1f6' 'start' '700')
        (Write-Label 693 270.5 11.2 "·  $menu" '#8c96a7' 'start' '500')
        # Authentic light-gray center Fix pill surrounded by staggered hexagonal Q1-Q6 tiles
        '<g filter="url(#fixShadow)">'
        '  <rect x="616" y="400" width="116" height="34" rx="6" fill="url(#quickFix)" stroke="#f6f8fb" stroke-opacity="0.65" stroke-width="0.9"/>'
        '  <line x1="624" y1="401" x2="724" y2="401" stroke="#ffffff" stroke-opacity="0.8" stroke-width="0.8"/>'
        '</g>'
        (Write-Label 674 421.5 12.5 'Fix' '#1c2129' 'middle' '600')

        # === REALISTIC HORIZONTAL DIGITAL PEN (matching HuionTablet Digital Pen tab) ===
        # Soft grounded studio shadow under stylus
        '<ellipse cx="256" cy="747" rx="194" ry="6.2" fill="#000000" opacity="0.62" filter="url(#penShadow)"/>'
        # Metallic brushed slate-blue tail end cap (left = upper end)
        '<g clip-path="url(#clipPenCap)">'
        '  <rect x="56" y="702" width="30" height="36" fill="url(#penCapMetal)"/>'
        $capBrush
        '</g>'
        '<path d="M58.5 703H86V737H58.5A2.5 2.5 0 0 1 56 734.5V705.5A2.5 2.5 0 0 1 58.5 703Z" fill="none" stroke="#8594ad" stroke-opacity="0.35" stroke-width="0.9"/>'
        # Seam dividing metallic tail cap from matte barrel
        '<line x1="86" y1="703" x2="86" y2="737" stroke="#0d0f13" stroke-width="1.6"/>'
        '<line x1="87.4" y1="703.5" x2="87.4" y2="736.5" stroke="#ffffff" stroke-opacity="0.13" stroke-width="0.8"/>'
        # Ergonomic matte charcoal stylus barrel (gentle waist taper & smooth grip flare near cone)
        '<path d="M86 703H230C254 703 268 703.9 286 703.9C304 703.9 318 701.2 338 701.2H344V738.8H338C318 738.8 304 736.1 286 736.1C268 736.1 254 737 230 737H86Z" fill="url(#penBody)" stroke="#121418" stroke-width="1"/>'
        # Soft overhead matte cylindrical specular highlight strip
        '<path d="M92 710.2H230C254 710.2 268 711.0 286 711.0C304 711.0 318 708.6 338 708.6" fill="none" stroke="#ffffff" stroke-opacity="0.11" stroke-width="1.7" stroke-linecap="round"/>'
        # Tapered ribbed matte nose cone (with 2 subtle recessed grip grooves near base)
        '<g clip-path="url(#clipPenCone)">'
        '  <path d="M344 701.2L426 714.2V725.8L344 738.8Z" fill="url(#penCone)"/>'
        '  <line x1="354" y1="700" x2="354" y2="740" stroke="#0d0f13" stroke-width="1.35" stroke-opacity="0.78"/>'
        '  <line x1="355.3" y1="700" x2="355.3" y2="740" stroke="#ffffff" stroke-width="0.6" stroke-opacity="0.075"/>'
        '  <line x1="364" y1="700" x2="364" y2="740" stroke="#0d0f13" stroke-width="1.35" stroke-opacity="0.78"/>'
        '  <line x1="365.3" y1="700" x2="365.3" y2="740" stroke="#ffffff" stroke-width="0.6" stroke-opacity="0.075"/>'
        '  <line x1="346" y1="709.6" x2="424" y2="717.0" stroke="#ffffff" stroke-opacity="0.10" stroke-width="1.2"/>'
        '</g>'
        '<path d="M344 701.2L426 714.2V725.8L344 738.8Z" fill="none" stroke="#111317" stroke-width="1"/>'
        # Molded parting seam between barrel flare and nose cone
        '<line x1="344" y1="701.2" x2="344" y2="738.8" stroke="#0b0d10" stroke-width="1.35"/>'
        '<line x1="345.2" y1="701.7" x2="345.2" y2="738.3" stroke="#ffffff" stroke-opacity="0.08" stroke-width="0.65"/>'
        # Narrow tapered nib collar & exposed rounded black nib tip
        '<path d="M426 714.2L445 716.8V723.2L426 725.8Z" fill="#1f2228" stroke="#0d0f12" stroke-width="0.9"/>'
        '<line x1="426.5" y1="716.5" x2="444" y2="718.2" stroke="#ffffff" stroke-opacity="0.15" stroke-width="0.85"/>'
        '<path d="M445 717.5L456.8 718.9A1.2 1.2 0 0 1 456.8 721.1L445 722.5Z" fill="url(#nibGrad)"/>'
        # Recessed dual barrel rocker button (P1 = upper left, P2 = near nib right) with silver-white rim
        '<rect x="174.5" y="710.5" width="125" height="19" rx="9.5" fill="#0c0e12"/>'
        '<path d="M184 712H235.6V728H184A8 8 0 0 1 184 712Z" fill="url(#penButtonScoop)"/>'
        '<path d="M238.9 712H290A8 8 0 0 1 290 728H238.9Z" fill="url(#penButton)"/>'
        '<rect x="176" y="712" width="122" height="16" rx="8" fill="none" stroke="#d9dfe8" stroke-width="1.3"/>'
        '<line x1="237.25" y1="712" x2="237.25" y2="728" stroke="#0b0d10" stroke-width="2.5"/>'
        '<line x1="235.6" y1="712.6" x2="235.6" y2="727.4" stroke="#d9dfe8" stroke-width="0.9"/>'
        '<line x1="238.9" y1="712.6" x2="238.9" y2="727.4" stroke="#d9dfe8" stroke-width="0.9"/>'
        # Subtle highlight bevel inside upper rocker scoop & lower rocker
        '<path d="M186 715.2H231" stroke="#ffffff" stroke-opacity="0.18" stroke-width="0.85" stroke-linecap="round"/>'
        '<path d="M243 715.2H288" stroke="#ffffff" stroke-opacity="0.15" stroke-width="0.85" stroke-linecap="round"/>'

        # Zero-crossing hairline callout connectors linking P1 & P2 cleanly without touching labels
        '<polyline points="207,711 207,675 654,675 654,693" fill="none" stroke="#3c4c63" stroke-width="1.2"/>'
        '<circle cx="207" cy="711" r="2.6" fill="#0b0d11" stroke="#7ea2c7" stroke-width="1.4"/>'
        '<circle cx="654" cy="694" r="2.2" fill="#7ea2c7"/>'
        '<polyline points="267,729 267,760 800,760 800,749" fill="none" stroke="#3c4c63" stroke-width="1.2"/>'
        '<circle cx="267" cy="729" r="2.6" fill="#0b0d11" stroke="#7ea2c7" stroke-width="1.4"/>'
        '<circle cx="800" cy="748" r="2.2" fill="#7ea2c7"/>'

        # Stylus card role labels & subtitle
        (Write-Label 502 688 9.8 'UPPER BARREL BUTTON' '#8291a6' 'start' '700' 'letter-spacing="0.5"')
        (Write-Label 708 688 9.8 'NEAR THE NIB' '#8291a6' 'start' '700' 'letter-spacing="0.5"')
        (Write-Label 912 725 13 $pen '#8e9bae' 'start' '500')

        # Footer legend centered cleanly on outer studio canvas (x=560)
        '<rect x="386" y="776" width="11" height="11" rx="2.5" fill="#1c2128" stroke="#0099ff" stroke-width="1.5"/>'
        (Write-Label 404 785.5 11.8 'OneNote Suite (.exe)' '#cbd5e1' 'start' '600')
        '<rect x="550" y="776" width="11" height="11" rx="2.5" fill="#252930" stroke="#8e97a6" stroke-width="1.15"/>'
        (Write-Label 568 785.5 11.8 'Shortcut / Driver / Unassigned' '#94a3b8' 'start' '500')

        # === KEY OVERLAYS (K1..K12, S1..S16, Q1..Q6, P1..P2) ===
        foreach ($key in $layout.keys) {
            $b = @($map.bindings | Where-Object keyId -eq $key.id)
            if ($b.Count -ne 1) { throw "Expected one binding for $($key.id)" }
            $binding = $b[0]
            $isTool = [bool]$binding.toolId

            if ($key.group -eq 'press-keys') {
                $isLeft = ($key.x -lt 100)
                $kp = Get-PairedKeyPath $key.x $key.y $key.width $key.height $isLeft
                $fill = if ($isTool) { 'url(#keyTool)' } else { 'url(#keyDefault)' }
                $stroke = if ($isTool) { '#0099ff' } else { '#9aa3b2' }
                $sOp = if ($isTool) { '0.92' } else { '0.68' }
                $sw = if ($isTool) { '1.25' } else { '1.0' }
                '<path d="{0}" fill="{1}" stroke="{2}" stroke-opacity="{3}" stroke-width="{4}" filter="url(#keyShadow)"/>' -f $kp,$fill,$stroke,$sOp,$sw
                # Subtle molded top edge catchlight (echoing curved top lip of H1060P keycaps)
                '<line x1="{0}" y1="{1}" x2="{2}" y2="{1}" stroke="#ffffff" stroke-opacity="0.16" stroke-width="0.9"/>' -f ($key.x + 6),($key.y + 1),($key.x + $key.width - 6)
                # Subtle bottom bevel shadow line
                '<line x1="{0}" y1="{1}" x2="{2}" y2="{1}" stroke="#000000" stroke-opacity="0.28" stroke-width="0.8"/>' -f ($key.x + 6),($key.y + $key.height - 1.2),($key.x + $key.width - 6)
                # Tiny embossed vertical tactile bump matching H1060P physical key ridge
                $ridgeX = $key.x + $key.width - 6.5
                $ridgeY = $key.y + [math]::Floor(($key.height - 16) / 2)
                '<rect x="{0}" y="{1}" width="1.6" height="16" rx="0.8" fill="#000000" fill-opacity="0.38"/>' -f $ridgeX,$ridgeY
                '<rect x="{0}" y="{1}" width="0.8" height="16" rx="0.4" fill="#ffffff" fill-opacity="0.20"/>' -f ($ridgeX + 0.9),$ridgeY
            } elseif ($key.group -eq 'soft-keys') {
                if ($isTool) {
                    '<rect x="{0}" y="{1}" width="{2}" height="{3}" rx="5" fill="url(#softTool)" stroke="#0099ff" stroke-opacity="0.92" stroke-width="1.15"/>' -f $key.x,$key.y,$key.width,$key.height
                    '<line x1="{0}" y1="{1}" x2="{2}" y2="{1}" stroke="#7cc8ff" stroke-opacity="0.26" stroke-width="0.8"/>' -f ($key.x + 5),($key.y + 1),($key.x + $key.width - 5)
                } else {
                    '<rect x="{0}" y="{1}" width="{2}" height="{3}" rx="5" fill="none" stroke="#535c6b" stroke-opacity="0.34" stroke-width="0.85"/>' -f $key.x,$key.y,$key.width,$key.height
                }
            } elseif ($key.group -eq 'quick-menu') {
                $fill = 'url(#quickTile)'
                $stroke = if ($isTool) { '#0099ff' } else { '#667082' }
                $sw = if ($isTool) { '1.25' } else { '1.0' }
                '<g filter="url(#cardShadow)">'
                '  <rect x="{0}" y="{1}" width="{2}" height="{3}" rx="6" fill="{4}" stroke="{5}" stroke-opacity="0.92" stroke-width="{6}"/>' -f $key.x,$key.y,$key.width,$key.height,$fill,$stroke,$sw
                '  <line x1="{0}" y1="{1}" x2="{2}" y2="{1}" stroke="#ffffff" stroke-opacity="0.11" stroke-width="0.8"/>' -f ($key.x + 7),($key.y + 1),($key.x + $key.width - 7)
                '</g>'
            } else {
                $fill = if ($isTool) { 'url(#keyTool)' } else { 'url(#keyDefault)' }
                $stroke = if ($isTool) { '#0099ff' } else { '#8b95a6' }
                $sOp = if ($isTool) { '0.92' } else { '0.58' }
                $sw = if ($isTool) { '1.25' } else { '1.0' }
                '<rect x="{0}" y="{1}" width="{2}" height="{3}" rx="8" fill="{4}" stroke="{5}" stroke-opacity="{6}" stroke-width="{7}" filter="url(#keyShadow)"/>' -f $key.x,$key.y,$key.width,$key.height,$fill,$stroke,$sOp,$sw
                '<line x1="{0}" y1="{1}" x2="{2}" y2="{1}" stroke="#ffffff" stroke-opacity="0.14" stroke-width="0.8"/>' -f ($key.x + 8),($key.y + 1),($key.x + $key.width - 8)
            }

            $icon = if ($key.group -ne 'soft-keys') { Get-KeyIcon $binding } else { $null }
            if ($icon) {
                $box = if ($key.group -eq 'stylus') { 28 } else { 26 }
                $scale = if ($key.group -eq 'stylus') { 0.96 } else { 0.9 }
                $ix = $key.x + $(if ($key.group -eq 'quick-menu') { 9 } else { 8 })
                $iy = $key.y + [math]::Floor(($key.height - $box) / 2)
                $icx = $ix + ($box / 2.0)
                $icy = $iy + ($box / 2.0)
                $iconBg = if ($icon.Bg -eq '#f7f8fa') { '#edf0f5' } else { '#111419' }
                $iconBorder = if ($icon.Bg -eq '#f7f8fa') { '#c7ced9' } else { '#363e4d' }
                '<rect x="{0}" y="{1}" width="{2}" height="{2}" rx="6" fill="{3}" stroke="{4}" stroke-width="0.9"/>' -f $ix,$iy,$box,$iconBg,$iconBorder
                '<g transform="translate({0},{1}) scale({2})">{3}</g>' -f $icx,$icy,$scale,$icon.Svg
                $tx = $ix + $box + $(if ($key.group -eq 'quick-menu') { 9 } else { 8 })
                $midY = $key.y + [math]::Floor($key.height / 2)
                $idColor = if ($isTool) { '#6cc4ff' } else { '#a6b0bf' }
                Write-Label $tx ($midY - 5.5) 9.8 $key.id $idColor 'start' '700' 'letter-spacing="0.3"'
                $lblSize = if ($binding.label.Length -ge 12) { 11.4 } elseif ($binding.label.Length -ge 10) { 11.9 } else { 12.8 }
                Write-Label $tx ($midY + 11.0) $lblSize $binding.label '#f3f5f8' 'start' '600'
            } else {
                $cx = $key.x + ($key.width / 2.0)
                $idColor = if ($isTool) { '#6cc4ff' } else { '#5a6372' }
                $lblColor = if ($isTool) { '#f3f5f8' } else { '#4d5564' }
                Write-Label $cx ($key.y + 14.5) 9.4 $key.id $idColor 'middle' '700'
                Write-Label $cx ($key.y + 33) 14.5 $binding.label $lblColor 'middle' '700'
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
