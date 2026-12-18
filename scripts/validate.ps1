# Validate the repository and build release candidates without touching the active installation.
. "$PSScriptRoot\common.ps1"
& "$PSScriptRoot\validate-manifests.ps1"
if (Get-ChildItem -LiteralPath "$Repo\configs" -Recurse -File -Filter '*.cfg') {
    throw 'Keep personal driver exports outside configs. Only the example diagram ships with this suite.'
}
$pages = @(Get-Item -LiteralPath "$Repo\README.md","$Repo\CONTRIBUTING.md")
foreach ($folder in 'tools','configs','docs','tests') {
    $pages += Get-ChildItem -LiteralPath "$Repo\$folder" -Recurse -File -Filter '*.md'
}
foreach ($page in $pages) {
    $body = Get-Content -LiteralPath $page.FullName -Raw -Encoding UTF8
    foreach ($match in [regex]::Matches($body, '\]\(([^)]+)\)')) {
        $link = $match.Groups[1].Value
        if ($link -match '^https://') { continue }
        if ($link.Contains('\')) { throw "Use forward slashes in $($page.FullName): $link" }
        $target = ($link -split '#')[0]
        if ($target -and !(Test-Path -LiteralPath (Join-Path $page.DirectoryName $target))) {
            throw "Broken link in $($page.FullName): $link"
        }
    }
}
Write-Host "Checked $($pages.Count) Markdown files"
& "$PSScriptRoot\build.ps1" -All
& "$PSScriptRoot\package.ps1" -All
& "$Repo\tests\run.ps1"
