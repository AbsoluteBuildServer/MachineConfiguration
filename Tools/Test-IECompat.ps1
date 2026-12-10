<#
.SYNOPSIS
    Checks the VisionPro web client for things Internet Explorer 11 / Edge IE mode cannot render.

.DESCRIPTION
    Scans what IE actually loads: the generated theme (*.ie.css), the inline <style> blocks and
    style="" attributes of the pages, Web.config and the theme links. It reports:

      ERROR  something IE drops or draws wrong (invisible text/icons, solid squares, missing colors):
             - var() or color-mix() without a plain-value fallback before it
             - CSS mask outside @supports (IE paints a solid box)
             - inset without top/right/bottom/left, display:grid, clamp()/min()/max(), 8-digit hex
             - page links theme-light.css instead of the generated theme-light.ie.css, or the file is missing
             - old player MIME types (application/vnd.absln.syncgroup|repository|filesystem|mediaplayer) on <object> tags
             - no X-UA-Compatible IE=edge header in Web.config
             - hard-coded white / light grey text in style="" attributes of templates and JS bundles
               (left over from the dark theme, unreadable on the light theme)
      WARN   cosmetic or "check it": filter / backdrop-filter, :has() / :focus-within / :focus-visible /
             :is() / :where() (IE ignores that whole rule), flex gap, placeholder color without :-ms-input-placeholder, sticky, object-fit, stale ?v= cache value,
             site file differs from staging.

    Exit code: 0 = no errors, 1 = errors found.

.EXAMPLE
    .\Test-IECompat.ps1
        Checks the installed site (C:\Program Files\ABSolutions\WebClient) and compares it with staging.
.EXAMPLE
    .\Test-IECompat.ps1 -Root F:\TestBinary\Binaries\Release\WebClient -NoCompare
        Checks the staging folder (the installer source) before building.
.EXAMPLE
    .\Test-IECompat.ps1 -IncludeAllCss -CsvPath C:\Temp\ie-report.csv
        Also scans every other style sheet under app\ and writes all findings to a CSV file.
#>
[CmdletBinding()]
param(
    [string]$Root  = 'C:\Program Files\ABSolutions\WebClient',
    [string]$Stage = 'F:\TestBinary\Binaries\Release\WebClient',
    [switch]$NoCompare,
    [switch]$IncludeAllCss,
    [switch]$ShowAll,
    [string]$CsvPath
)

$ErrorActionPreference = 'Stop'
if (-not (Test-Path -LiteralPath $Root)) { Write-Host "Folder not found: $Root" -ForegroundColor Red; exit 2 }
$Root = (Resolve-Path -LiteralPath $Root).Path

# ---------- fast CSS rule parser (handles nesting in @media / @supports, comments, strings) ----------
if (-not ('IeCompat.CssParser' -as [type])) {
Add-Type -Language CSharp -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
namespace IeCompat {
    public class CssRule {
        public string Selector; public string Context; public int Line; public List<string> Decls;
    }
    public static class CssParser {
        static readonly Regex Comments = new Regex(@"/\*[\s\S]*?\*/", RegexOptions.Compiled);
        public static string StripComments(string s) { return Comments.Replace(s, ""); }

        public static List<string> SplitDecls(string body) {
            List<string> outList = new List<string>();
            int start = 0, depth = 0; char quote = '\0';
            for (int i = 0; i < body.Length; i++) {
                char c = body[i];
                if (quote != '\0') { if (c == '\\') { i++; } else if (c == quote) { quote = '\0'; } continue; }
                if (c == '"' || c == '\'') { quote = c; }
                else if (c == '(') { depth++; }
                else if (c == ')') { if (depth > 0) depth--; }
                else if (c == ';' && depth == 0) { Add(outList, body.Substring(start, i - start)); start = i + 1; }
            }
            Add(outList, body.Substring(start));
            return outList;
        }
        static void Add(List<string> l, string s) { s = s.Trim(); if (s.Length > 0) l.Add(s); }

        // Rules are the innermost blocks; Context lists the enclosing at-rules (e.g. "@supports (...)").
        public static List<CssRule> Parse(string css, int baseLine) {
            List<CssRule> rules = new List<CssRule>();
            List<object[]> stack = new List<object[]>();   // prelude, bodyStart, hasChild, line
            int boundary = 0, line = baseLine, paren = 0, n = css.Length, i = 0;
            while (i < n) {
                char c = css[i];
                if (c == '/' && i + 1 < n && css[i + 1] == '*') {
                    int e = css.IndexOf("*/", i + 2); int end = e < 0 ? n : e + 2;
                    for (int k = i; k < end; k++) if (css[k] == '\n') line++;
                    i = end; continue;
                }
                if (c == '"' || c == '\'') {
                    int k = i + 1;
                    while (k < n && css[k] != c) { if (css[k] == '\\') k++; else if (css[k] == '\n') line++; k++; }
                    i = k + 1; continue;
                }
                if (c == '\n') line++;
                else if (c == '(') paren++;
                else if (c == ')') { if (paren > 0) paren--; }
                else if (paren == 0) {
                    if (c == '{') {
                        string pre = StripComments(css.Substring(boundary, i - boundary)).Trim();
                        if (stack.Count > 0) stack[stack.Count - 1][2] = true;
                        stack.Add(new object[] { pre, i + 1, false, line });
                        boundary = i + 1;
                    } else if (c == '}') {
                        if (stack.Count > 0) {
                            object[] top = stack[stack.Count - 1];
                            stack.RemoveAt(stack.Count - 1);
                            if (!(bool)top[2]) {
                                int bs = (int)top[1];
                                List<string> ctx = new List<string>();
                                foreach (object[] s in stack) ctx.Add((string)s[0]);
                                CssRule r = new CssRule();
                                r.Selector = Regex.Replace((string)top[0], @"\s+", " ");
                                r.Context = string.Join(" > ", ctx.ToArray());
                                r.Line = (int)top[3];
                                r.Decls = SplitDecls(StripComments(css.Substring(bs, i - bs)));
                                rules.Add(r);
                            }
                        }
                        boundary = i + 1;
                    } else if (c == ';') { boundary = i + 1; }
                }
                i++;
            }
            return rules;
        }
    }
}
'@
}

# ---------- findings ----------
$findings = New-Object System.Collections.Generic.List[object]
function Add-Finding([string]$Severity, [string]$Check, [string]$File, [int]$Line, [string]$Where) {
    if ($Where.Length -gt 150) { $Where = $Where.Substring(0, 147) + '...' }
    $findings.Add([pscustomobject]@{ Severity = $Severity; Check = $Check; File = $File; Line = $Line; Where = $Where })
}
function Get-Rel([string]$Path) { $Path.Substring($Root.Length).TrimStart('\') }

$unsupported = 'var\(|color-mix\(|\b(clamp|min|max)\('

# True when an earlier declaration in the same rule sets the same property to a value IE understands.
function Test-PlainBefore($decls, [int]$index, [string]$prop) {
    for ($k = $index - 1; $k -ge 0; $k--) {
        $d = $decls[$k]; $ci = $d.IndexOf(':'); if ($ci -lt 0) { continue }
        if ($d.Substring(0, $ci).Trim().ToLowerInvariant() -eq $prop -and $d.Substring($ci + 1) -notmatch $unsupported) { return $true }
    }
    return $false
}

function Test-Rules($rules, [string]$file, [string]$fileText) {
    $hasMsPlaceholder = $fileText -match ':-ms-input-placeholder'
    foreach ($r in $rules) {
        $sel = $r.Selector; $ctx = $r.Context; $where = $sel
        if ($ctx) { $where = "$sel   [in $ctx]" }
        if ($sel -match '^@(font-face|page)' -or $sel -match '^\d+%$|^(from|to)$') { continue }
        $ieOnly = $sel -match '-ms-fullscreen' -or $ctx -match '-ms-high-contrast'
        $props = @{}
        for ($i = 0; $i -lt $r.Decls.Count; $i++) {
            $d = $r.Decls[$i]; $ci = $d.IndexOf(':'); if ($ci -lt 1) { continue }
            $p = $d.Substring(0, $ci).Trim().ToLowerInvariant(); $v = $d.Substring($ci + 1)
            $props[$p] = $true
            if ($p.StartsWith('--')) { continue }                       # token definitions themselves

            if ($v -match 'var\(' -and -not (Test-PlainBefore $r.Decls $i $p)) {
                Add-Finding 'ERROR' 'var() without a plain fallback (IE drops it: color/font missing)' $file $r.Line "$where  { $p }"
            }
            if ($v -match 'color-mix\(' -and -not (Test-PlainBefore $r.Decls $i $p)) {
                Add-Finding 'ERROR' 'color-mix() without a plain fallback (IE drops it)' $file $r.Line "$where  { $p }"
            }
            if ($v -match '\b(clamp|min|max)\(' -and $v -notmatch 'var\(' -and -not (Test-PlainBefore $r.Decls $i $p)) {
                Add-Finding 'ERROR' 'clamp()/min()/max() without a fallback' $file $r.Line "$where  { $p }"
            }
            if ($p -match '^(-webkit-)?mask(-image|-size|-position|-repeat)?$' -and $ctx -notmatch '@supports' -and -not $ieOnly) {
                Add-Finding 'ERROR' 'CSS mask outside @supports (IE paints a solid box)' $file $r.Line $where
            }
            if ($v -match '#[0-9a-fA-F]{8}\b' -and $v -notmatch 'url\(') {
                Add-Finding 'ERROR' '8-digit hex color (IE drops it)' $file $r.Line "$where  { $p }"
            }
            if ($p -eq 'display' -and $v -match '\b(inline-)?grid\b') { Add-Finding 'ERROR' 'display:grid (IE11 only knows the old -ms-grid)' $file $r.Line $where }
            if ($p -eq 'filter' -and $v -notmatch 'progid') { Add-Finding 'WARN' 'filter ignored by IE (recolored images keep their original color)' $file $r.Line $where }
            if ($p -match '^(backdrop-filter|-webkit-backdrop-filter|mix-blend-mode|background-blend-mode)$') { Add-Finding 'WARN' 'blend / backdrop-filter ignored by IE' $file $r.Line $where }
            if ($p -match '^(row-|column-)?gap$') { Add-Finding 'WARN' 'flex gap ignored by IE (items touch)' $file $r.Line $where }
            if ($p -eq 'position' -and $v -match 'sticky') { Add-Finding 'WARN' 'position:sticky ignored by IE' $file $r.Line $where }
            if ($p -match '^(object-fit|aspect-ratio)$') { Add-Finding 'WARN' "$p ignored by IE" $file $r.Line $where }
        }
        if ($props.ContainsKey('inset') -and -not $props.ContainsKey('top')) {
            Add-Finding 'ERROR' 'inset without top/right/bottom/left (IE layer does not cover)' $file $r.Line $where
        }
        if (-not $ieOnly -and $sel -match ':(has|focus-within|focus-visible|is|where)\b') {
            Add-Finding 'WARN' ':has/:focus-within/:focus-visible/:is/:where - IE ignores the whole rule' $file $r.Line $where
        }
        if ($sel -match '::(placeholder|-webkit-input-placeholder)' -and -not $hasMsPlaceholder) {
            Add-Finding 'WARN' 'placeholder color without :-ms-input-placeholder (IE shows its default grey)' $file $r.Line $where
        }
    }
}

function Get-LineAt([string]$text, [int]$index) { ([regex]::Matches($text.Substring(0, $index), "`n")).Count + 1 }
function Read-Text([string]$path) { [IO.File]::ReadAllText($path) }

# SHA-1 (first 10 hex) of the file without a BOM: the value tools\theme-ie-fallback.js puts in ?v=
function Get-ThemeHash([string]$path) {
    $b = [IO.File]::ReadAllBytes($path)
    $o = 0; if ($b.Length -ge 3 -and $b[0] -eq 0xEF -and $b[1] -eq 0xBB -and $b[2] -eq 0xBF) { $o = 3 }
    $sha = [Security.Cryptography.SHA1]::Create()
    (-join ($sha.ComputeHash($b, $o, $b.Length - $o) | ForEach-Object { $_.ToString('x2') })).Substring(0, 10)
}

# ---------- what to scan ----------
$cssFiles = @('app\css\theme-tokens.ie.css', 'app\css\theme-light.ie.css') |
    ForEach-Object { Join-Path $Root $_ } | Where-Object { Test-Path -LiteralPath $_ }
if ($IncludeAllCss) {
    $cssFiles += Get-ChildItem -LiteralPath (Join-Path $Root 'app') -Recurse -Filter *.css -File |
        Where-Object { $_.Name -notmatch '^theme-(light|tokens)(\.ie)?\.css$' } | ForEach-Object { $_.FullName }
}
$htmlFiles = @()
foreach ($dir in 'Views', 'loginApp\login') {
    $p = Join-Path $Root $dir
    if (Test-Path -LiteralPath $p) { $htmlFiles += Get-ChildItem -LiteralPath $p -Filter *.html -File | ForEach-Object { $_.FullName } }
}

Write-Host "Checking $Root for IE11 / Edge IE mode problems..." -ForegroundColor Cyan

# ---------- style sheets ----------
foreach ($f in $cssFiles) {
    $text = Read-Text $f
    Test-Rules ([IeCompat.CssParser]::Parse($text, 1)) (Get-Rel $f) $text
}

# ---------- pages ----------
foreach ($f in $htmlFiles) {
    $text = Read-Text $f; $rel = Get-Rel $f
    foreach ($m in [regex]::Matches($text, '(?is)<style\b[^>]*>(.*?)</style>')) {
        $g = $m.Groups[1]
        Test-Rules ([IeCompat.CssParser]::Parse($g.Value, (Get-LineAt $text $g.Index))) $rel $g.Value
    }
    foreach ($m in [regex]::Matches($text, '(?i)\sstyle\s*=\s*("([^"]*)"|''([^'']*)'')')) {
        $body = $m.Groups[2].Value + $m.Groups[3].Value
        if (-not $body.Trim()) { continue }
        $rule = New-Object IeCompat.CssRule
        $rule.Selector = 'style="' + $body.Trim() + '"'; $rule.Context = ''; $rule.Line = Get-LineAt $text $m.Index
        $rule.Decls = [IeCompat.CssParser]::SplitDecls($body)
        Test-Rules @($rule) $rel $body
    }
    # Theme links: IE needs the generated *.ie.css, and ?v= must match so IE does not keep an old copy.
    foreach ($m in [regex]::Matches($text, '(?i)/app/css/(theme-[a-z]+)(\.ie)?\.css(\?v=([^"''\s>]*))?')) {
        $line = Get-LineAt $text $m.Index
        if (-not $m.Groups[2].Success) {
            Add-Finding 'ERROR' 'page links the var()-only theme instead of the generated .ie.css' $rel $line $m.Value; continue
        }
        $ie = Join-Path $Root ('app\css\' + $m.Groups[1].Value + '.ie.css')
        if (-not (Test-Path -LiteralPath $ie)) { Add-Finding 'ERROR' 'linked theme file is missing' $rel $line $m.Value; continue }
        $h = Get-ThemeHash $ie
        if ($m.Groups[4].Value -ne $h) {
            Add-Finding 'WARN' "theme ?v= does not match the file (expected ?v=$h): IE may show a cached old theme" $rel $line $m.Value
        }
    }
    # Player objects with the old MIME type are never created by the installed player plugin.
    foreach ($m in [regex]::Matches($text, '(?i)<object\b[^>]*type\s*=\s*["'']application/vnd\.absln\.(syncgroup|repository|filesystem|mediaplayer)\b')) {
        Add-Finding 'ERROR' 'old player MIME type (use application/abs.visionpro.*)' $rel (Get-LineAt $text $m.Index) $m.Value
    }
}

# ---------- hard-coded dark-theme text colors in templates and bundles (unreadable on the light theme) ----------
# White / light grey text (contrast under 3:1 on white) in style="" attributes, unless the same style sets a
# background it is readable on. Player / video overlays are skipped.
function Get-Lum([int[]]$c) {
    $v = $c | ForEach-Object { $x = $_ / 255; if ($x -le 0.03928) { $x / 12.92 } else { [math]::Pow(($x + 0.055) / 1.055, 2.4) } }
    0.2126 * $v[0] + 0.7152 * $v[1] + 0.0722 * $v[2]
}
function ConvertTo-Rgb([string]$s) {
    $s = $s.Trim().ToLowerInvariant()
    $names = @{ white = '#ffffff'; silver = '#c0c0c0'; lightgrey = '#d3d3d3'; lightgray = '#d3d3d3'; gainsboro = '#dcdcdc'; whitesmoke = '#f5f5f5' }
    if ($names.ContainsKey($s)) { $s = $names[$s] }
    if ($s -match '^#([0-9a-f]{3}|[0-9a-f]{6})$') {
        $h = $Matches[1]; if ($h.Length -eq 3) { $h = -join ($h.ToCharArray() | ForEach-Object { "$_$_" }) }
        return @([convert]::ToInt32($h.Substring(0, 2), 16), [convert]::ToInt32($h.Substring(2, 2), 16), [convert]::ToInt32($h.Substring(4, 2), 16))
    }
    if ($s -match '^rgba?\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*(?:,\s*([\d.]+))?') {
        if ($Matches[4] -and [double]$Matches[4] -lt 0.6) { return $null }   # (mostly) transparent: not a real color
        return @([int]$Matches[1], [int]$Matches[2], [int]$Matches[3])
    }
    return $null
}
function Get-Contrast([int[]]$a, [int[]]$b) { $x = Get-Lum $a; $y = Get-Lum $b; ([math]::Max($x, $y) + 0.05) / ([math]::Min($x, $y) + 0.05) }

$templateFiles = @()
foreach ($dir in 'app\_main', 'app\modules', 'loginApp') {
    $p = Join-Path $Root $dir
    if (Test-Path -LiteralPath $p) {
        $templateFiles += Get-ChildItem -LiteralPath $p -Recurse -File -Include *.html, *.js |
            Where-Object { ($_.Extension -eq '.html' -or $_.Extension -eq '.js') -and $_.FullName -notmatch '\\lib\\|\.min\.js$' } |
            ForEach-Object { $_.FullName }
    }
}
$templateFiles += @('app\content\js1\js1.min.js', 'app\content\js2\js2') | ForEach-Object { Join-Path $Root $_ } | Where-Object { Test-Path -LiteralPath $_ }
$styleAttr = [regex]'style\s*=\s*\\?["'']([^"'']*)'
$colorDecl = [regex]'(?<![-\w])color\s*:\s*(#[0-9a-fA-F]{3,6}\b|rgba?\([^)]*\)|white|silver|lightgr[ae]y|gainsboro|whitesmoke)'
foreach ($f in $templateFiles) {
    $text = Read-Text $f; $rel = Get-Rel $f
    foreach ($m in $styleAttr.Matches($text)) {
        $style = $m.Groups[1].Value
        if ($style -notmatch 'color') { continue }
        foreach ($c in $colorDecl.Matches($style)) {
            $rgb = ConvertTo-Rgb $c.Groups[1].Value
            if (-not $rgb) { continue }
            if (([Linq.Enumerable]::Max([int[]]$rgb) - [Linq.Enumerable]::Min([int[]]$rgb)) -gt 40) { continue }   # status colors are not greys
            if ((Get-Contrast $rgb @(255, 255, 255)) -ge 3) { continue }
            $ctx = $text.Substring([math]::Max(0, $m.Index - 120), [math]::Min(120, $m.Index))
            if ($ctx -match 'player|video-?overlay|osd|tooltip|balloon|us-spinner|vlc') { continue }
            $bg = [regex]::Match($style, 'background(?:-color)?\s*:\s*(#[0-9a-fA-F]{3,6}\b|rgba?\([^)]*\)|[a-z]+)')
            if ($bg.Success) { $b = ConvertTo-Rgb $bg.Groups[1].Value; if ($b -and (Get-Contrast $rgb $b) -ge 3) { continue } }
            Add-Finding 'ERROR' 'hard-coded white / light grey text (unreadable on the light theme)' $rel (Get-LineAt $text $m.Index) ('style="' + $style.Trim() + '"')
        }
    }
    # Dark-theme backgrounds hard-coded inline (dark boxes in light dialogs / pages). Video, player, map overlays
    # and sticky notes are dark on purpose and skipped.
    if ($rel -match '\\modules\\pane\\|monitoring\.tpl\.html$') { continue }
    foreach ($m in $styleAttr.Matches($text)) {
        $style = $m.Groups[1].Value
        $bg = [regex]::Match($style, '(?<![-\w])background(?:-color)?\s*:\s*(#[0-9a-fA-F]{3,6}\b|rgba?\([^)]*\)|black)')
        if (-not $bg.Success) { continue }
        $rgb = ConvertTo-Rgb ($bg.Groups[1].Value -replace '^black$', '#000000')
        if (-not $rgb -or (Get-Lum $rgb) -gt 0.08) { continue }
        $ctx = $text.Substring([math]::Max(0, $m.Index - 220), [math]::Min(220, $m.Index)) + $style
        if ($ctx -match 'player|video|vlc|osd|snapshot|timeline|canvas|sticky-?note|getStickyNoteBox|vertical-devider|cancel-btn|black-?screen|vp-loading|spinner|overlay') { continue }
        Add-Finding 'WARN' 'hard-coded dark background (dark box on the light theme)' $rel (Get-LineAt $text $m.Index) ('style="' + $style.Trim() + '"')
    }
}

# ---------- Web.config: keep Edge IE mode on the IE11 engine, not an old document mode ----------
$wc = Join-Path $Root 'Web.config'
if (Test-Path -LiteralPath $wc) {
    if ((Read-Text $wc) -notmatch '(?i)name\s*=\s*"X-UA-Compatible"\s+value\s*=\s*"IE=edge"') {
        Add-Finding 'ERROR' 'Web.config has no X-UA-Compatible IE=edge header (IE mode may use an old document mode)' 'Web.config' 0 'system.webServer/httpProtocol/customHeaders'
    }
} else { Add-Finding 'WARN' 'Web.config not found' 'Web.config' 0 $Root }

$siteList = 'C:\ProgramData\ABSln\ie-sitelist.xml'
if (-not (Test-Path -LiteralPath $siteList)) { Add-Finding 'WARN' 'Edge IE-mode site list not found (pages may open in normal Edge, without the player)' $siteList 0 '' }

# ---------- installed site vs staging ----------
if (-not $NoCompare -and (Test-Path -LiteralPath $Stage) -and ((Resolve-Path -LiteralPath $Stage).Path -ne $Root)) {
    foreach ($f in @($cssFiles + $htmlFiles + $wc + (Join-Path $Root 'app\css\theme-light.css'))) {
        if (-not (Test-Path -LiteralPath $f)) { continue }
        $rel = Get-Rel $f; $s = Join-Path $Stage $rel
        if (-not (Test-Path -LiteralPath $s)) { continue }
        if ((Get-FileHash -LiteralPath $f).Hash -ne (Get-FileHash -LiteralPath $s).Hash) {
            Add-Finding 'WARN' 'site file differs from staging (run Show-UpdatedUI.ps1)' $rel 0 $s
        }
    }
}

# ---------- report ----------
$errors = @($findings | Where-Object Severity -eq 'ERROR')
$warns  = @($findings | Where-Object Severity -eq 'WARN')
foreach ($grp in ($findings | Sort-Object @{ e = { if ($_.Severity -eq 'ERROR') { 0 } else { 1 } } }, Check | Group-Object Severity, Check)) {
    $first = $grp.Group[0]
    $color = 'Yellow'; if ($first.Severity -eq 'ERROR') { $color = 'Red' }
    Write-Host ''
    Write-Host ("[{0}] {1}  ({2})" -f $first.Severity, $first.Check, $grp.Count) -ForegroundColor $color
    $max = 10; if ($ShowAll) { $max = [int]::MaxValue }
    $grp.Group | Select-Object -First $max | ForEach-Object {
        $loc = $_.File; if ($_.Line -gt 0) { $loc = "$($_.File):$($_.Line)" }
        Write-Host "    $loc  $($_.Where)"
    }
    if ($grp.Count -gt $max) { Write-Host "    ... $($grp.Count - $max) more (use -ShowAll or -CsvPath)" -ForegroundColor DarkGray }
}

if ($CsvPath) { $findings | Export-Csv -LiteralPath $CsvPath -NoTypeInformation -Encoding UTF8; Write-Host "`nAll findings written to $CsvPath" }

Write-Host ''
Write-Host ("Scanned {0} style sheet(s) and {1} page(s): {2} error(s), {3} warning(s)." -f $cssFiles.Count, $htmlFiles.Count, $errors.Count, $warns.Count) -ForegroundColor Cyan
if ($errors.Count) {
    Write-Host 'Errors break rendering in IE mode. Theme colors: fix the source and rebuild (tools\theme-ie-fallback.js regenerates *.ie.css).' -ForegroundColor Red
    exit 1
}
Write-Host 'No IE-mode rendering errors found.' -ForegroundColor Green
exit 0
