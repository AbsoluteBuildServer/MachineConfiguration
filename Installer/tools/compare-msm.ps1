param([string]$Old, [string]$New, [string]$WorkDir = "$env:TEMP\msmdiff")
# Dumps selected MSI tables to text (module-GUID suffixes stripped), then diffs old vs new.
$queries = [ordered]@{
  Component      = @(5, 'SELECT `Component`,`ComponentId`,`Directory_`,`Attributes`,`KeyPath` FROM `Component`')
  File           = @(4, 'SELECT `File`,`Component_`,`FileName`,`Attributes` FROM `File`')
  Directory      = @(3, 'SELECT `Directory`,`Directory_Parent`,`DefaultDir` FROM `Directory`')
  Registry       = @(6, 'SELECT `Registry`,`Root`,`Key`,`Name`,`Value`,`Component_` FROM `Registry`')
  ServiceInstall = @(9, 'SELECT `ServiceInstall`,`Name`,`DisplayName`,`ServiceType`,`StartType`,`ErrorControl`,`Dependencies`,`Component_`,`Description` FROM `ServiceInstall`')
  ServiceControl = @(5, 'SELECT `ServiceControl`,`Name`,`Event`,`Wait`,`Component_` FROM `ServiceControl`')
  CustomAction   = @(4, 'SELECT `Action`,`Type`,`Source`,`Target` FROM `CustomAction`')
  ExecSequence   = @(5, 'SELECT `Action`,`Sequence`,`BaseAction`,`After`,`Condition` FROM `ModuleInstallExecuteSequence`')
}
$guidSuffix = '\.[0-9A-F]{8}_[0-9A-F]{4}_[0-9A-F]{4}_[0-9A-F]{4}_[0-9A-F]{12}'
New-Item -ItemType Directory -Force $WorkDir | Out-Null
$installer = New-Object -ComObject WindowsInstaller.Installer

foreach ($side in @(@('old', $Old), @('new', $New))) {
  $db = $installer.OpenDatabase($side[1], 0)
  foreach ($t in $queries.Keys) {
    $cols = $queries[$t][0]; $sql = $queries[$t][1]
    $lines = New-Object System.Collections.Generic.List[string]
    try {
      $view = $db.OpenView($sql)
      [void]$view.Execute()
      while ($true) {
        $rec = $view.Fetch()
        if ($null -eq $rec) { break }
        $vals = New-Object System.Collections.Generic.List[string]
        for ($k = 1; $k -le $cols; $k++) { $vals.Add([string]$rec.StringData($k)) }
        $line = [string]::Join(' | ', $vals) -replace $guidSuffix, ''
        $lines.Add($line)
      }
      [void]$view.Close()
    } catch { $lines.Add("<error: $($_.Exception.Message)>") }
    $sorted = [string[]]($lines | Sort-Object)
    [System.IO.File]::WriteAllLines("$WorkDir\$($side[0])_$t.txt", $sorted)
  }
  [void][System.Runtime.InteropServices.Marshal]::ReleaseComObject($db)
}

foreach ($t in $queries.Keys) {
  $o = [System.IO.File]::ReadAllLines("$WorkDir\old_$t.txt")
  $n = [System.IO.File]::ReadAllLines("$WorkDir\new_$t.txt")
  $diff = @(Compare-Object -ReferenceObject $o -DifferenceObject $n)
  "=== $t : old=$($o.Length) new=$($n.Length) differences=$($diff.Count)"
  foreach ($d in $diff) { "  $(if ($d.SideIndicator -eq '<=') {'OLD only'} else {'NEW only'}): $($d.InputObject)" }
}
