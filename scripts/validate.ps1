# Validate the repository and build release candidates without touching the active installation.
. "$PSScriptRoot\common.ps1"
& "$PSScriptRoot\validate-manifests.ps1"
& "$PSScriptRoot\render-shortcuts.ps1" -Check
if (Get-ChildItem -LiteralPath "$Repo\configs" -Recurse -File -Filter '*.cfg') {
    throw 'Keep personal driver exports outside configs. Only the example diagram ships with this suite.'
}
$pages = @(Get-Item -LiteralPath "$Repo\README.md","$Repo\CONTRIBUTING.md")
foreach ($folder in 'tools','configs','docs','tests') {
    $pages += Get-ChildItem -LiteralPath "$Repo\$folder" -Recurse -File -Filter '*.md'
}
# Fail without echoing private values into terminal output or CI logs.
$privateReference = '(?:[a-z]:[\\/]Users[\\/]|/Users/[^/]+/|/home/[^/]+/|onenote:/{1,2}|https?://(?:[^/]+\.)?(?:sharepoint\.com|1drv\.ms|onedrive\.live\.com)/)'
foreach ($diagram in Get-ChildItem -Path "$Repo\docs","$Repo\tools","$Repo\configs" -Recurse -File -Filter '*.svg') {
    $svg = Get-Content -LiteralPath $diagram.FullName -Raw -Encoding UTF8
    if ($svg -match $privateReference) {
        throw "Check diagram for personal paths or notebook links: $($diagram.Name)"
    }
    try { $document = [xml]$svg } catch { throw "Invalid SVG in $($diagram.FullName)" }
    if (!$document.svg.title) { throw "Missing diagram title in $($diagram.FullName)" }
}
# Index plain section headings before resolving cross-page fragments.
$headings = @{}
foreach ($page in $pages) {
    $body = Get-Content -LiteralPath $page.FullName -Raw -Encoding UTF8
    if ($body -match $privateReference) {
        throw "Check Markdown for personal paths or notebook links: $($page.Name)"
    }
    $headings[$page.FullName] = @(foreach ($heading in [regex]::Matches($body, '(?m)^#{1,6} +(.+)$')) {
        $title = $heading.Groups[1].Value -replace '<[^>]+>', ''
        ($title.Trim().ToLowerInvariant() -replace '[^\p{L}\p{N}_ -]', '') -replace ' ', '-'
    })
    foreach ($anchor in [regex]::Matches($body, '<a id="([a-z0-9-]+)"></a>')) {
        $headings[$page.FullName] += $anchor.Groups[1].Value
    }
}
foreach ($page in $pages) {
    $body = Get-Content -LiteralPath $page.FullName -Raw -Encoding UTF8
    # Include inline HTML icons as well as Markdown links and images.
    foreach ($match in [regex]::Matches($body, '\]\((?<url>[^)]+)\)|<img\s+[^>]*?src="(?<url>[^"]+)"')) {
        $link = $match.Groups['url'].Value
        if ($link -match '^https://') { continue }
        if ($link.Contains('\')) { throw "Use forward slashes in $($page.FullName): $link" }
        $target, $fragment = $link -split '#', 2
        $path = $page.FullName
        if ($target) { $path = [IO.Path]::GetFullPath((Join-Path $page.DirectoryName $target)) }
        if (!(Test-Path -LiteralPath $path)) { throw "Broken link in $($page.FullName): $link" }
        if ($fragment -and $headings[$path] -cnotcontains $fragment) {
            throw "Unknown heading in $($page.FullName): $link"
        }
    }
}
Write-Host "Checked $($pages.Count) Markdown files"
& "$PSScriptRoot\build.ps1" -All
& "$PSScriptRoot\package.ps1" -All
& "$Repo\tests\run.ps1"
