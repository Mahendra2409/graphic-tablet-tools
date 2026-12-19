# Render self-contained SVGs from the original OneNote ribbon captures.
param([switch]$Check)
$ErrorActionPreference = 'Stop'
$folder = Join-Path $PSScriptRoot '..\docs\assets\onenote'
$utf8 = New-Object Text.UTF8Encoding($false)

function Get-RibbonImage($name, $width, $height, $source = $folder) {
    $data = [IO.File]::ReadAllBytes((Join-Path $source "$name.png"))
    # PNG IHDR dimensions, big endian. New captures require a coordinate review.
    foreach ($offset in 16,20) {
        $size = 0
        foreach ($i in 0..3) { $size = $size * 256 + $data[$offset + $i] }
        $expected = if ($offset -eq 16) { $width } else { $height }
        if ($size -ne $expected) { throw "Review coordinates for $name.png" }
    }
    '<image width="{0}" height="{1}" xlink:href="data:image/png;base64,{2}"/>' -f $width,$height,[Convert]::ToBase64String($data)
}

function Write-Diagram($name, $title, $height, $content) {
    $path = Join-Path $folder "$name.svg"
    $svg = @"
<svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" viewBox="0 0 920 $height" width="920" height="$height" font-family="Segoe UI,Arial,sans-serif" fill="#f3f5f8">
<title>$title</title>
<rect width="920" height="$height" rx="18" fill="#0b0d11"/>
$content
</svg>
"@
    $svg = $svg.Replace("`r","").TrimEnd() + "`n"
    if ($Check) {
        if (![IO.File]::Exists($path) -or [IO.File]::ReadAllText($path).Replace("`r","") -cne $svg) {
            throw "Outdated $name.svg. Run scripts\render-shortcuts.ps1"
        }
    } else { [IO.File]::WriteAllText($path, $svg, $utf8) }
}

# Reuse the guide icons so the overview stays in sync with the individual tools.
function Write-IconRow($items, $left, $top, $spacing) {
    $tools = Join-Path $PSScriptRoot '..\tools\onenote'
    foreach ($slug in $items.Keys) {
        $icon = Get-RibbonImage "$slug/assets/icon" 128 128 $tools
        @"
<g transform="translate($left $top)">
  <g transform="translate(-24 0) scale(.375)">$icon</g>
  <text y="70" text-anchor="middle" font-size="14" font-weight="600">$($items[$slug])</text>
</g>
"@
        $left += $spacing
    }
}
$commands = [ordered]@{
    'select-and-type' = 'Select'
    'lasso-select' = 'Lasso Select'
    'eraser' = 'Eraser'
    'text-pen' = 'Text Pen'
    'laser-pointer' = 'Laser Pointer'
    'panning-hand' = 'Panning Hand'
    'insert-space' = 'Insert Space'
}
$actions = [ordered]@{
    'pen-slots' = 'Pen Slots'
    'pen-menu' = 'Radial Pen Menu'
    'switch-pens' = 'Switch Between Two Pens'
    'pen-eraser' = 'Pen &#8596; Eraser'
}
Write-Diagram 'catalog' 'OneNote ribbon commands, pen shortcuts and Tablet Doctor' 302 @"
<rect x="14" y="14" width="762" height="132" rx="12" fill="#f6f8fc"/>
<rect x="788" y="14" width="118" height="132" rx="12" fill="#f6f8fc"/>
<g fill="#1b2433">
  <g font-size="16" font-weight="700" fill="#7025a4">
    <text x="36" y="40">Draw</text><text x="847" y="40" text-anchor="middle">View</text>
  </g>
  <path d="M36 47h41m751 0h38" stroke="#8425bb" stroke-width="3"/>
  $(Write-IconRow $commands 71 58 108)
  $(Write-IconRow @{ 'zoom-100' = 'Zoom 100%' } 847 58 0)
</g>
<rect x="14" y="158" width="713" height="130" rx="12" fill="#111e30" stroke="#22476b"/>
<rect x="739" y="158" width="167" height="130" rx="12" fill="#101e20" stroke="#24544c"/>
<g font-size="16" font-weight="700">
  <text x="36" y="186" fill="#76ccff">Pen shortcuts</text>
  <text x="822" y="186" text-anchor="middle" fill="#72e3bc">Utility</text>
</g>
$(Write-IconRow $actions 97 200 178)
$(Write-IconRow @{ 'tablet-doctor' = 'Tablet Doctor' } 822 200 0)
"@

$draw = Get-RibbonImage 'draw' 1626 160
$view = Get-RibbonImage 'view' 1377 160
Write-Diagram 'button' 'A button launches Pen Slot 02.exe for the second editable pen' 260 @"
<defs>
  <linearGradient id="shell" x2="0" y2="1"><stop stop-color="#374255"/><stop offset="1" stop-color="#181e28"/></linearGradient>
  <linearGradient id="barrel"><stop stop-color="#8595ab"/><stop offset=".38" stop-color="#f2f7ff"/><stop offset="1" stop-color="#8391a3"/></linearGradient>
  <pattern id="dots" width="16" height="16" patternUnits="userSpaceOnUse"><circle cx="1" cy="1" r="1" fill="#344155"/></pattern>
  <pattern id="paper" width="18" height="18" patternUnits="userSpaceOnUse"><path d="M0 18V0H18" fill="none" stroke="#d6e1ef"/></pattern>
</defs>
<rect width="920" height="260" rx="18" fill="url(#dots)" opacity=".43"/>
<g font-weight="600" font-size="18">
  <text x="32" y="42">Press a button</text>
  <text x="288" y="42">Run the launcher</text>
  <text x="550" y="42">Draw with the second pen</text>
</g>
<rect x="32" y="80" width="186" height="134" rx="14" fill="url(#shell)" stroke="#677891"/>
<rect x="72" y="93" width="132" height="108" rx="5" fill="#11161e" stroke="#46556b"/>
<path d="M85 114v-8h8m90 0h8v8m0 66v8h-8m-90 0h-8v-8" fill="none" stroke="#7d8da3"/>
<path d="M48 109h8m-8 50h8m-8 25h8" stroke="#8493a7" stroke-width="9" stroke-linecap="round"/>
<circle cx="52" cy="134" r="17" fill="#075589" stroke="#44b9ff"/>
<rect x="42" y="128" width="20" height="12" rx="5" fill="#5ed2ff" stroke="#fff"/>
<g transform="translate(111 174) rotate(43)">
  <rect x="-7" y="-133" width="14" height="116" rx="7" fill="url(#barrel)"/>
  <path d="M-7 -22L0 0L7 -22" fill="#aebfd6"/><path d="M0 -6V0" stroke="#fff" stroke-width="2"/>
  <rect x="-2" y="-70" width="4" height="27" rx="2" fill="#41556e"/>
</g>
<path d="M234 147h36l-9 -9m9 9l-9 9M495 147h36l-9 -9m9 9l-9 9" fill="none" stroke="#68c6ff" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
<rect x="288" y="119" width="190" height="56" rx="10" fill="#122639" stroke="#36b4ff"/>
<text x="383" y="154" font-family="Consolas,monospace" font-weight="bold" font-size="19" text-anchor="middle">Pen Slot 02.exe</text>
<rect x="550" y="64" width="340" height="168" rx="9" fill="#fff"/>
<svg x="552" y="69" width="336" height="108" viewBox="310 39 300 90" overflow="hidden">
  $draw
  <rect x="370" y="45" width="59" height="79" rx="6" fill="none" stroke="#008ae0" stroke-width="3"/>
</svg>
<rect x="550" y="177" width="340" height="51" fill="url(#paper)"/>
<path d="M550 177h340" stroke="#cfdae8"/>
<path d="M579 212q25 -31 43 -13t52 0q24 -17 47 3t63 0q18 -13 33 -4t39 -4" fill="none" stroke="#004f8b" stroke-width="5" stroke-linecap="round"/>
"@

# Keep the leaders in the coordinate system of the captured Draw tab.
Write-Diagram 'toolbar' 'Draw contains the ink and editing tools. View contains the 100% command.' 382 @"
<g font-weight="600" font-size="22">
  <text x="28" y="40">Draw</text>
  <text x="28" y="267">View</text>
</g>
<text x="892" y="39" text-anchor="end" fill="#bbcbe0" font-size="16">Count only the editable pens and highlighters.</text>
<svg x="28" y="58" width="864" height="150" viewBox="55 39 1010 176" overflow="hidden">
  <svg x="55" y="39" width="1010" height="97" viewBox="55 39 1010 97" overflow="hidden">$draw</svg>
  <g stroke="#28acff" stroke-width="2.5" fill="none">
    <path d="M220 116v29l-28 23h-34M280 116v52M760 116v52"/>
    <path d="M311 130v15h418v-15M520 145v23"/>
  </g>
  <g font-size="19" font-weight="600" text-anchor="middle">
    <text x="158" y="195">Eraser</text>
    <text x="280" y="195">Text Pen</text>
    <text x="520" y="195" fill="#74ceff">Pen Slots 01&#8211;07</text>
    <text x="760" y="195">Laser Pointer</text>
  </g>
</svg>
<path d="M28 224h864" stroke="#303949"/>
<svg x="120" y="245" width="292" height="120" viewBox="806 39 243 100" overflow="hidden">
  $view
  <rect x="923" y="74" width="78" height="31" rx="5" fill="none" stroke="#008ae0" stroke-width="3"/>
</svg>
<g font-size="17">
  <text x="447" y="283" fill="#bbcbe0">The box shows the current zoom.</text>
  <text x="447" y="317" font-size="20" font-weight="600">Choose 100% below it to reset the page.</text>
</g>
"@

# The source gallery runs from the eraser at x=220 to Laser Pointer at x=760.
$labels = for ($i = 0; $i -lt 10; $i++) {
    $x = 55 + $i * 90
    $number = $i - 1
    if ($number -in 1..7) {
        '<rect x="{0}" y="196" width="50" height="32" rx="9" fill="#144f7d"/><text x="{1}" y="219">0{2}</text>' -f ($x-25),$x,$number
    } else {
        '<text x="{0}" y="218" fill="#aab9cb" font-size="16">Skip</text>' -f $x
    }
}
Write-Diagram 'order' 'Pen order in OneNote. Count the seven editable positions from left to right.' 250 @"
<text x="25" y="35" font-weight="600" font-size="21">Pen order in OneNote</text>
<text x="895" y="35" text-anchor="end" fill="#9aadc3" font-size="16">Draw &#183; Pens</text>
<svg x="10" y="51" width="900" height="135" viewBox="190 39 600 90" overflow="hidden">$draw</svg>
<g text-anchor="middle" font-size="20" font-weight="bold">
$($labels -join "`n")
</g>
"@

# Keep the two orders visible even in viewers that disable SVG animation.
$pens = foreach ($color in 'gray','blue','orange','red') {
    $image = Get-RibbonImage "pens/$color-pen" 60 60
    "<g id=""$color"">$image</g>"
}
Write-Diagram 'reorder' 'Pen Slot 03.exe picks orange before the swap and red afterwards' 288 @"
<style>
  @media (prefers-reduced-motion: no-preference) {
    .stroke { stroke-dasharray: 400; animation: write 1.4s ease-out backwards; }
    .second { animation-delay: 1.9s; }
  }
  @keyframes write { from { stroke-dashoffset: 400; } to { stroke-dashoffset: 0; } }
</style>
<defs>
  $($pens -join "`n")
  <g id="row">
    <rect width="312" height="80" rx="10" fill="#fff"/>
    <rect x="160" y="4" width="70" height="72" rx="7" fill="#e5f4ff" stroke="#008ae0" stroke-width="3"/>
    <use xlink:href="#gray" x="9" y="10"/>
    <use xlink:href="#blue" x="87" y="10"/>
    <path d="M335 40h40l-9 -9m9 9l-9 9" fill="none" stroke="#68c6ff" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
    <rect x="400" width="298" height="80" rx="10" fill="#fff"/>
    <path d="M400 27h298M400 54h298" stroke="#deebf8"/>
  </g>
  <path id="ink" d="M423 52q29 -47 57 -20t61 0q18 -19 36 4t47 4q23 -17 51 -1" stroke-width="6" stroke-linecap="round" fill="none"/>
</defs>
<g font-weight="600" font-size="18">
  <text x="28" y="42" fill="#75ccff" font-family="Consolas,monospace">Pen Slot 03.exe</text>
  <text x="590" y="42">Result on the page</text>
  <text x="28" y="113">Before</text>
  <text x="28" y="221">After the swap</text>
</g>
<g text-anchor="middle" fill="#b9c7d8" font-weight="600" font-size="18">
  <text x="229" y="42">01</text><text x="307" y="42">02</text>
  <text x="385" y="42" fill="#75ccff">03</text><text x="463" y="42">04</text>
</g>
<g transform="translate(190 66)">
  <use xlink:href="#row"/>
  <use xlink:href="#orange" x="165" y="10"/><use xlink:href="#red" x="243" y="10"/>
  <use xlink:href="#ink" class="stroke" stroke="#ed8a15"/>
</g>
<g transform="translate(190 174)">
  <use xlink:href="#row"/>
  <use xlink:href="#red" x="165" y="10"/><use xlink:href="#orange" x="243" y="10"/>
  <use xlink:href="#ink" class="stroke second" stroke="#e81123"/>
</g>
"@

# Each rectangle is measured on the original, unscaled screenshot.
function Write-Control($slug, $label, $hint, $left, $top, $width, $height, $start, $span) {
    $tab = 'Draw'
    $image = $draw
    if ($slug -eq 'zoom-100') { $tab = 'View'; $image = $view }
    $displayWidth = [int][Math]::Round($span * 1.14)
    $x = 648 - [int]($displayWidth / 2)
    Write-Diagram $slug "OneNote $tab - $label" 162 @"
<text x="29" y="41" fill="#70caff" font-size="16" font-weight="600">OneNote &#183; $tab</text>
<text x="29" y="82" font-size="25" font-weight="600">$label</text>
<text x="29" y="119" fill="#b9c7d8" font-size="17">$hint</text>
<svg x="$x" y="24" width="$displayWidth" height="114" viewBox="$start 39 $span 100" preserveAspectRatio="none" overflow="hidden">
  $image
  <rect x="$left" y="$top" width="$width" height="$height" rx="5" fill="none" stroke="#16adff" stroke-width="3"/>
</svg>
"@
}
Write-Control 'select-and-type' 'Select' 'Select objects or type text.' 64 43 51 90 0 430
Write-Control 'lasso-select' 'Lasso Select' 'Trace a loop around ink.' 117 43 56 90 0 430
Write-Control 'eraser' 'Eraser' 'Use the current eraser settings.' 193 44 54 79 0 430
Write-Control 'text-pen' 'Text Pen' 'Turn handwriting into text.' 253 44 54 79 179 431
Write-Control 'laser-pointer' 'Laser Pointer' 'Make a temporary mark.' 733 44 54 79 490 361
Write-Control 'panning-hand' 'Panning Hand' 'Drag to move the page.' 859 43 62 90 610 390
Write-Control 'insert-space' 'Insert Space' 'Drag between notes.' 1007 43 58 90 852 318
Write-Control 'zoom-100' '100%' 'Reset the current page zoom.' 923 74 78 31 806 243
# The two captures illustrate distinct zoom states, not a recording of the action.
$before = Get-RibbonImage 'view-210' 1377 166
Write-Diagram 'zoom-example' 'View tab examples at 210% and 100% zoom' 243 @"
<g font-size="19" font-weight="600" text-anchor="middle">
  <text x="225" y="38">Before &#183; 210%</text>
  <text x="695" y="38">After &#183; 100%</text>
</g>
<svg x="31" y="56" width="388" height="160" viewBox="810 39 243 100" overflow="hidden">
  $before
  <rect x="927" y="74" width="78" height="31" rx="5" fill="none" stroke="#16adff" stroke-width="2.5"/>
</svg>
<path d="M438 135h44l-10 -10m10 10l-10 10" fill="none" stroke="#68c6ff" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
<svg x="501" y="56" width="388" height="160" viewBox="806 39 243 100" overflow="hidden">
  $view
  <rect x="951" y="41" width="90" height="32" rx="5" fill="none" stroke="#16adff" stroke-width="2.5"/>
</svg>
"@
