<#
  Converts a decompiled Advanced Installer merge module (wix msi decompile output) into clean WiX v5 source.
  - File sources come from the module's .aip (File rows), falling back to its SynchronizedFolder roots.
  - Component GUIDs, file/short names and ABS_* custom actions are kept unchanged.
  - AI firewall tables      -> fw:FirewallException
  - AI service fail actions -> util:ServiceConfig
  - AI trial popup, AI_* properties, AI-only binaries and data setters are removed.
  - Remaining AI_DATA_SETTER_n actions are renamed CAD_<target action>.
  Usage: convert-module.ps1 -Decompiled X.decompiled.xml -Aip Module_X.aip -Out Module_X.wxs
#>
param([string]$Decompiled, [string]$Aip, [string]$Out)
$ErrorActionPreference = 'Stop'

$ns = 'http://wixtoolset.org/schemas/v4/wxs'
$fwNs = 'http://wixtoolset.org/schemas/v4/wxs/firewall'
$utilNs = 'http://wixtoolset.org/schemas/v4/wxs/util'
$guidSuffix = '\.[0-9A-F]{8}_[0-9A-F]{4}_[0-9A-F]{4}_[0-9A-F]{4}_[0-9A-F]{12}$'

[xml]$doc = Get-Content $Decompiled -Raw
$m = New-Object System.Xml.XmlNamespaceManager $doc.NameTable
$m.AddNamespace('w', $ns)
$mod = $doc.SelectSingleNode('//w:Module', $m)
function Select-All($xpath) { @($doc.SelectNodes($xpath, $m)) }
function Remove-Nodes($xpath) { foreach ($n in (Select-All $xpath)) { [void]$n.ParentNode.RemoveChild($n) } }
$warnings = New-Object System.Collections.Generic.List[string]

# ---------- 1. File sources from the .aip ----------
$aipText = Get-Content $Aip -Raw
$aipDir = Split-Path $Aip -Parent
$srcById = @{}
foreach ($r in [regex]::Matches($aipText, '<ROW File="([^"]+)"[^>]*?SourcePath="([^"]+)"')) { $srcById[$r.Groups[1].Value] = $r.Groups[2].Value }
$syncRoots = @{}
$syncBlock = [regex]::Match($aipText, '(?s)<COMPONENT cid="caphyon.advinst.msicomp.SynchronizedFolderComponent">.*?</COMPONENT>').Value
foreach ($r in [regex]::Matches($syncBlock, '<ROW Directory_="([^"]+)" SourcePath="([^"]+)"')) { $syncRoots[$r.Groups[1].Value] = $r.Groups[2].Value }

$fromSync = 0
foreach ($f in (Select-All '//w:File')) {
  $id = $f.GetAttribute('Id')
  if ($srcById.ContainsKey($id)) { $rel = $srcById[$id] }
  else {
    # Walk up to a synchronized-folder root, collecting directory names.
    $parts = @($f.GetAttribute('Name')); $node = $f.ParentNode; $rel = $null
    while ($node -and $node.LocalName -ne 'Module') {
      if ($node.LocalName -eq 'Directory') {
        $dirId = $node.GetAttribute('Id')
        if ($syncRoots.ContainsKey($dirId)) { $rel = (@($syncRoots[$dirId]) + $parts) -join '\'; break }
        $parts = @($node.GetAttribute('Name')) + $parts
      }
      $node = $node.ParentNode
    }
    if (-not $rel) { $warnings.Add("No source path for file '$id' (kept extracted copy)"); continue }
    $fromSync++
  }
  $rel = [System.Net.WebUtility]::HtmlDecode($rel).Replace('/', '\')
  if ([System.IO.Path]::IsPathRooted($rel)) {
    # Absolute path in the .aip: make it relative to the .aip folder when it lives in the same repo.
    $repoRoot = (Resolve-Path (Join-Path $aipDir '..')).Path.TrimEnd('\')
    if ($rel.StartsWith($repoRoot + '\', [System.StringComparison]::OrdinalIgnoreCase)) { $rel = '..\' + $rel.Substring($repoRoot.Length + 1) }
    else { $warnings.Add("File '$id' comes from outside the repo: $rel"); $f.SetAttribute('Source', $rel); continue }
  }
  if (-not (Test-Path -LiteralPath (Join-Path $aipDir $rel))) { $warnings.Add("Source missing on disk: $rel") }
  $f.SetAttribute('Source', "`$(var.AipDir)\$rel")
}

# ---------- 2. Firewall rules ----------
$fwRows = Select-All '//w:CustomTable[@Id="AI_FirewallException"]/w:Row'
$firstSvcComp = $doc.SelectSingleNode('//w:Component[w:ServiceInstall]', $m)
foreach ($row in $fwRows) {
  $d = @{}; foreach ($c in $row.SelectNodes('w:Data', $m)) { $d[$c.GetAttribute('Column')] = $c.GetAttribute('Value') }
  if ($d.Direction -ne '1' -or $d.Action -ne '1' -or $d.Enabled -ne '1' -or $d.Condition -ne '1') {
    $warnings.Add("Firewall rule $($d.FirewallException) is not a plain inbound allow rule; check by hand")
  }
  $fw = $doc.CreateElement('fw', 'FirewallException', $fwNs)
  $fw.SetAttribute('Id', $d.FirewallException); $fw.SetAttribute('Name', $d.DisplayName)
  if ($d.Port -and $d.Port -ne '*') { $fw.SetAttribute('Port', $d.Port) }
  if ($d.Protocol -and $d.Protocol -ne 'ANY') { $fw.SetAttribute('Protocol', $d.Protocol.ToLower()) }
  $fw.SetAttribute('Scope', $(if ($d.Scope -eq '*') { 'any' } else { $d.Scope }))
  if ($d.Profiles -eq '7') { $fw.SetAttribute('Profile', 'all') } else { $warnings.Add("Firewall rule $($d.FirewallException) has Profiles=$($d.Profiles); check by hand") }
  $target = $firstSvcComp
  if ($d.AppPath -ne 'System') {
    $fileId = ($d.AppPath.Trim('[', ']').TrimStart('#')) -replace $guidSuffix, ''
    $fw.SetAttribute('Program', "[#$fileId]")
    $target = $doc.SelectSingleNode("//w:Component[w:File[@Id='$fileId']]", $m)
  }
  [void]$target.AppendChild($fw)
}

# ---------- 3. Service failure actions ----------
$actMap = @{ '0' = 'none'; '1' = 'restart'; '2' = 'reboot'; '3' = 'runCommand' }
foreach ($row in (Select-All '//w:CustomTable[@Id="AI_ServiceConfigFailureActions"]/w:Row')) {
  $d = @{}; foreach ($c in $row.SelectNodes('w:Data', $m)) { $d[$c.GetAttribute('Column')] = $c.GetAttribute('Value') }
  $svc = $doc.SelectSingleNode("//w:Component[@Id='$($d.Component_)']/w:ServiceInstall[@Name='$($d.Name)']", $m)
  if (-not $svc) { $warnings.Add("Failure actions for service '$($d.Name)' found no ServiceInstall"); continue }
  $acts = $d.Actions -split '\[~\]'; $delays = $d.DelayActions -split '\[~\]'
  $cfg = $doc.CreateElement('util', 'ServiceConfig', $utilNs)
  $cfg.SetAttribute('FirstFailureActionType', $actMap[$acts[0]])
  $cfg.SetAttribute('SecondFailureActionType', $actMap[$acts[1]])
  $cfg.SetAttribute('ThirdFailureActionType', $actMap[$acts[2]])
  $cfg.SetAttribute('ResetPeriodInDays', $d.ResetPeriod)
  $cfg.SetAttribute('RestartServiceDelayInSeconds', [string]([int]$delays[0] / 1000))
  [void]$svc.AppendChild($cfg)
}

# ---------- 4. Data setters: rename useful ones, mark AI-only ones for removal ----------
$customs = Select-All '//w:InstallExecuteSequence/w:Custom'
$drop = New-Object System.Collections.Generic.HashSet[string]
$rename = @{}
$used = New-Object System.Collections.Generic.HashSet[string]
foreach ($ca in (Select-All '//w:CustomAction[starts-with(@Id,"AI_DATA_SETTER")]')) {
  $id = $ca.GetAttribute('Id'); $prop = $ca.GetAttribute('Property')
  if ($prop -ne 'CustomActionData') { $target = $prop }
  else {
    $next = $customs | Where-Object { $_.GetAttribute('After') -eq $id -or $_.GetAttribute('Before') -eq $id } | Select-Object -First 1
    $after = $customs | Where-Object { $_.GetAttribute('Action') -eq $id } | Select-Object -First 1
    $target = if ($next) { $next.GetAttribute('Action') } elseif ($after) { $after.GetAttribute('Before') } else { '' }
  }
  if (-not $target -or $target -like 'AI_*' -or $ca.GetAttribute('Value') -like '*AI_ModuleId*') { [void]$drop.Add($id); continue }
  # Short names: merge modules append a 37-char GUID suffix and sequence columns are limited.
  $short = $target -replace '^ABS_', ''
  $abbrev = [ordered]@{ 'TaskSchedular_Delete' = 'DelTask'; 'SetServiceFailure' = 'SvcFail'; 'SetServiceDisabled' = 'DisableSvc';
    'SetServiceAutomatic' = 'AutoSvc'; 'StopService' = 'StopSvc'; 'StartService' = 'StartSvc'; 'DeleteDirectory' = 'DelDir';
    'KillProcess' = 'Kill'; 'RegisterLicence' = 'RegLic'; 'ChangePowerPlan' = 'PowerPlan' }
  foreach ($k in $abbrev.Keys) { $short = $short.Replace($k, $abbrev[$k]) }
  $base = 'CAD_' + $short; if ($base.Length -gt 20) { $base = $base.Substring(0, 20) }
  $new = $base; $i = 2; while (-not $used.Add($new)) { $new = $base.Substring(0, [Math]::Min(18, $base.Length)) + "_$i"; $i++ }
  $rename[$id] = $new
}
foreach ($ca in (Select-All '//w:CustomAction[starts-with(@Id,"AI_") and not(starts-with(@Id,"AI_DATA_SETTER"))]')) { [void]$drop.Add($ca.GetAttribute('Id')) }

# Re-anchor anything sequenced relative to a dropped action, then remove dropped actions.
foreach ($seq in (Select-All '//w:InstallExecuteSequence | //w:InstallUISequence')) {
  $changed = $true
  while ($changed) {
    $changed = $false
    foreach ($c in @($seq.SelectNodes('w:Custom', $m))) {
      foreach ($attr in 'After', 'Before') {
        $ref = $c.GetAttribute($attr)
        if ($ref -and $drop.Contains($ref)) {
          $dropped = $seq.SelectSingleNode("w:Custom[@Action='$ref']", $m)
          $c.RemoveAttribute($attr)
          if ($dropped.GetAttribute('After')) { $c.SetAttribute('After', $dropped.GetAttribute('After')) }
          elseif ($dropped.GetAttribute('Before')) { $c.SetAttribute('Before', $dropped.GetAttribute('Before')) }
          else { $warnings.Add("Action $($c.GetAttribute('Action')) was anchored to $ref, which had no anchor") }
          $changed = $true
        }
      }
    }
  }
}
foreach ($id in $drop) { Remove-Nodes "//w:CustomAction[@Id='$id']"; Remove-Nodes "//w:Custom[@Action='$id']" }
foreach ($k in $rename.Keys) {
  foreach ($n in (Select-All "//w:CustomAction[@Id='$k']")) { $n.SetAttribute('Id', $rename[$k]) }
  foreach ($a in 'Action', 'After', 'Before') { foreach ($n in (Select-All "//w:Custom[@$a='$k']")) { $n.SetAttribute($a, $rename[$k]) } }
}

# ---------- 5. Remove remaining Advanced Installer pieces ----------
Remove-Nodes '//w:CustomTable'
Remove-Nodes '//w:Binary[@Id="aicustact.dll" or @Id="NetFirewall.dll"]'
Remove-Nodes '//w:Property[starts-with(@Id,"AI_")]'
Remove-Nodes '//w:UI/w:ProgressText[starts-with(@Action,"AI_")]'
foreach ($e in (Select-All '//w:UI | //w:InstallUISequence | //w:InstallExecuteSequence')) { if (-not $e.HasChildNodes) { [void]$e.ParentNode.RemoveChild($e) } }
$leftover = $doc.OuterXml -split "`n" | Select-String '"AI_(?!INSTALL_MODE)|\[AI_' | ForEach-Object { $_.Line.Trim() }
foreach ($l in $leftover) { $warnings.Add("Leftover AI reference: $l") }

$caBin = $doc.SelectSingleNode('//w:Binary[@Id="CustomActions.Comm"]', $m)
if ($caBin) { $caBin.SetAttribute('SourceFile', '$(var.CustomActionsDll)') }
$mod.SetAttribute('Version', '$(var.ModuleVersion)')
$doc.DocumentElement.SetAttribute('xmlns:fw', $fwNs)
$doc.DocumentElement.SetAttribute('xmlns:util', $utilNs)

$settings = New-Object System.Xml.XmlWriterSettings
$settings.Indent = $true; $settings.Encoding = New-Object System.Text.UTF8Encoding $false
$w = [System.Xml.XmlWriter]::Create($Out, $settings); $doc.Save($w); $w.Close()

"Converted $(Split-Path $Out -Leaf): $((Select-All '//w:File').Count) files ($fromSync via synchronized folders), $($fwRows.Count) firewall rules, $($rename.Count) data setters renamed, $($drop.Count) AI actions removed"
foreach ($x in $warnings) { "  WARNING: $x" }

