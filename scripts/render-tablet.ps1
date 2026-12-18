param([switch]$Check)
. "$PSScriptRoot\common.ps1"

function Write-Label($X, $Y, $Size, $Text, $Color = '#ffffff', $Anchor = 'start') {
    $safe = [Security.SecurityElement]::Escape($Text)
    '<text x="{0}" y="{1}" font-size="{2}" fill="{3}" text-anchor="{4}">{5}</text>' -f $X,$Y,$Size,$Color,$Anchor,$safe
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
    $soft = 'SOFT KEYS    /    NUMBER = SLOT     ? = CHECK IN DRIVER'
    if (@($map.bindings | Where-Object status -ne 'suggested').Count -eq 0) {
        $banner = 'EXAMPLE LAYOUT'
        $menu = 'Suggested tiles'
        $pen = 'Suggested buttons'
        $soft = 'SOFT KEYS    /    NUMBER = SLOT     - = UNASSIGNED'
    }
    $svg = @(
        '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {0} {1}" font-family="Inter, Segoe UI, sans-serif">' -f $layout.width,$layout.height
        "<title>$([Security.SecurityElement]::Escape($meta.name)) - $banner</title>"
        '<rect width="100%" height="100%" rx="24" fill="#090909"/>'
        (Write-Label 40 49 28 $layout.model)
        (Write-Label 1080 48 17 "$($meta.targetApp.ToUpperInvariant())    /    $banner" '#bbbbbb' 'end')
        '<rect x="24" y="82" width="1072" height="493" rx="24" fill="#141414" stroke="#444"/>'
        '<rect x="342" y="130" width="734" height="418" rx="16" fill="#090909" stroke="#333"/>'
        (Write-Label 45 124 16 'PRESS KEYS' '#bbbbbb')
        (Write-Label 358 115 16 $soft '#bbbbbb')
        (Write-Label 709 290 20 'Quick Menu' '#ffffff' 'middle')
        (Write-Label 709 315 15 $menu '#bbbbbb' 'middle')
        (Write-Label 709 514 16 'Blue outline = launcher      /      Gray = other or unassigned' '#bbbbbb' 'middle')
        '<path d="M71 645l54-14h260a14 14 0 0 1 0 28H125z" fill="#262626" stroke="#999"/>'
        '<path d="M71 645l54-14v28z" fill="#999"/>'
        '<rect x="163" y="638" width="92" height="14" rx="7" fill="#555"/>'
        '<path d="M209 638v14" stroke="#141414" stroke-width="3"/>'
        (Write-Label 438 606 14 'UPPER BUTTON' '#bbbbbb')
        (Write-Label 640 606 14 'NEAR THE NIB' '#bbbbbb')
        (Write-Label 855 649 16 $pen '#bbbbbb')
        foreach ($key in $layout.keys) {
            $b = @($map.bindings | Where-Object keyId -eq $key.id)
            if ($b.Count -ne 1) { throw "Expected one binding for $($key.id)" }
            $binding = $b[0]
            $stroke = if ($binding.toolId) { '#0099ff' } else { '#444444' }
            $cx = $key.x + [math]::Floor($key.width / 2)
            '<rect x="{0}" y="{1}" width="{2}" height="{3}" rx="9" fill="#1c1c1c" stroke="{4}"/>' -f $key.x,$key.y,$key.width,$key.height,$stroke
            Write-Label $cx ($key.y+18) 12 $key.id '#bbbbbb' 'middle'
            Write-Label $cx ($key.y+40) 17 $binding.label '#ffffff' 'middle'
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
