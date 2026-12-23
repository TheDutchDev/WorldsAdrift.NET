<#
.SYNOPSIS
Gets the old writings that players could find in chests, so that they can be found on the local server too.
.DESCRIPTION
The texts belong to the makers of the game, so they are not in this project. This reads them from the fan wiki
(https://worldsadrift.fandom.com/wiki/Codex) into a file on your own computer. Restart the server afterwards.
.PARAMETER Path
Where to put the file. The server looks for it in its data folder.
#>
param([string] $Path = (Join-Path $PSScriptRoot 'src\Host\data\lore.json'))

$ErrorActionPreference = 'Stop'
$address = 'https://worldsadrift.fandom.com/api.php'

function Get-CodexPage {
    $query = @{
        action = 'query'; format = 'json'; formatversion = 2
        generator = 'categorymembers'; gcmtitle = 'Category:Codex'; gcmtype = 'page'; gcmlimit = 50
        prop = 'revisions'; rvprop = 'content'; rvslots = 'main'
    }
    do {
        $answer = Invoke-RestMethod -Uri $address -Body $query -UseBasicParsing
        $answer.query.pages
        $more = $answer.PSObject.Properties['continue']
        if ($more) { foreach ($part in $more.Value.PSObject.Properties) { $query[$part.Name] = $part.Value } }
    } while ($more)
}

function ConvertTo-PlainText([string] $markup) {
    $text = $markup -replace '(?i)\s*</blockquote>\s*<blockquote>\s*', "`n`n" -replace '(?i)<br\s*/?>', "`n"
    $text = $text -replace '<[^>]+>', '' -replace "'{2,}", '' -replace '\{\{[^}]*\}\}', ''
    $text = $text -replace '\[\[(?:[^\]|]*\|)?([^\]]*)\]\]', '$1' -replace '\r', '' -replace '\n{3,}', "`n`n"
    [Net.WebUtility]::HtmlDecode($text).Trim()
}

$pieces = foreach ($page in Get-CodexPage | Where-Object title -Like 'Codex - *') {
    # What comes after the last section are links to other pages.
    $content = $page.revisions[0].slots.main.content -replace '(?s)\{\{NavbarCodex.*$', '' -replace '\[\[Category:[^\]]*\]\]', ''
    $sections = [regex]::Matches($content, '(?ism)^==\s*Section\s+(\d+)([^=\r\n]*)==\s*$(.*?)(?=^==|\z)')
    $total = ($sections | ForEach-Object { [int] $_.Groups[1].Value } | Measure-Object -Maximum).Maximum
    foreach ($section in $sections) {
        $text = ConvertTo-PlainText $section.Groups[3].Value
        if ($text) {
            [pscustomobject] @{
                title = $page.title.Substring('Codex - '.Length)
                number = [int] $section.Groups[1].Value
                piecesInSet = [int] $total
                text = $text
            }
        }
    }
}

$pieces = @($pieces | Sort-Object title, number -Unique)
if ($pieces.Count -eq 0) { throw 'The wiki did not give any writings.' }

$Path = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Path)
$null = New-Item -ItemType Directory -Force (Split-Path $Path)
[IO.File]::WriteAllText($Path, (ConvertTo-Json -InputObject $pieces -Depth 3))
"$($pieces.Count) pieces of $(@($pieces.title | Select-Object -Unique).Count) writings are in $Path."
