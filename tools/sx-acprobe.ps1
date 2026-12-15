<#
  sx-acprobe.ps1 - sample the anti-cheat state machine until it breaks.
  scanobj rows are filtered to real objects: first qword must equal the klass.
#>
[CmdletBinding()]
param(
  [string] $Sx = 'C:\Users\Administrator\Desktop\test\test\build\bin\Release\sx-find.exe',
  [int] $WaitSec = 240
)
$ErrorActionPreference = 'Continue'

function Hx([uint64]$v) { '0x{0:X}' -f $v }
function Q([string]$va) {
  $o = & $Sx peek $va 8 2>$null
  $l = ($o | Where-Object { $_ -match '^[0-9A-Fa-f]{16}\s' } | Select-Object -First 1)
  if (-not $l) { return [uint64]0 }
  $tok = @(($l.Trim() -split '\s+') | Select-Object -Skip 1)
  if ($tok.Count -eq 0) { return [uint64]0 }
  $b = New-Object byte[] 8
  for ($i = 0; $i -lt $tok.Count -and $i -lt 8; $i++) { $b[$i] = [Convert]::ToByte($tok[$i],16) }
  [BitConverter]::ToUInt64($b,0)
}
function Str([string]$va) {
  $p = Q $va
  if ($p -le 0x10000) { return '' }
  $len = [int](Q (Hx ($p + 0x10)))
  if ($len -le 0 -or $len -gt 400) { return '' }
  $o = & $Sx peek (Hx ($p + 0x14)) ([Math]::Min($len * 2, 400)) 2>$null
  $l = ($o | Where-Object { $_ -match '^[0-9A-Fa-f]{16}\s' } | Select-Object -First 1)
  if (-not $l) { return '' }
  $bytes = @(($l.Trim() -split '\s+') | Select-Object -Skip 1 | ForEach-Object { [Convert]::ToByte($_,16) })
  (([Text.Encoding]::Unicode.GetString([byte[]]$bytes)) -split "`0")[0]
}
function FindObj([string]$klass, [int]$max = 60) {
  $kv = [uint64]::Parse($klass.Substring(2),'HexNumber')
  $rows = & $Sx scanobj $klass $max 2>$null | Where-Object { $_.Trim() -match '^[0-9A-Fa-f]{16}$' } | ForEach-Object { $_.Trim() }
  foreach ($r in $rows) {
    $va = [uint64]::Parse($r,'HexNumber')
    if ((Q (Hx $va)) -eq $kv) { return $r }
  }
  return $null
}

$deadline = (Get-Date).AddSeconds($WaitSec)
$acKlass = $null; $gmKlass = $null
while ((Get-Date) -lt $deadline -and -not $acKlass) {
  $out = & $Sx table 2>$null
  $m = [regex]::Match(($out -join "`n"), 'band=([0-9A-Fa-f]+)-([0-9A-Fa-f]+)')
  if ($m.Success) {
    $lo = [uint64]::Parse($m.Groups[1].Value,'HexNumber'); $hi = [uint64]::Parse($m.Groups[2].Value,'HexNumber')
    $l2 = Hx ($lo - 0x100000000); $h2 = Hx ($hi + 0x100000000)
    foreach ($n in 'EosAntiCheatModel','EosGlobalModel') {
      $hits = & $Sx findname $n $l2 $h2 2>$null
      $line = $hits | Where-Object { $_.Trim() -match ('^klass=[0-9A-Fa-f]+\s+name="' + $n + '"') } | Where-Object { $_ -match 'ns="Game\.Global\.EpicOnlineServices"' } | Select-Object -First 1
      if ($line) {
        $k = [regex]::Match([string]$line,'klass=([0-9A-Fa-f]+)').Groups[1].Value
        if ($n -eq 'EosAntiCheatModel') { $acKlass = Hx ([uint64]::Parse($k,'HexNumber')) } else { $gmKlass = Hx ([uint64]::Parse($k,'HexNumber')) }
      }
    }
  }
  if (-not $acKlass) { Start-Sleep -Seconds 2 }
}
if (-not $acKlass) { 'no klass'; return }
"acKlass $acKlass"

$ac = FindObj $acKlass
if (-not $ac) { 'no validated instance'; return }
"instance $ac"
$gm = $null
if ($gmKlass) { $gm = FindObj $gmKlass }
"gm $gm"

for ($i = 0; $i -lt 150; $i++) {
  $va = [uint64]::Parse($ac,'HexNumber')
  $req = (Q (Hx ($va + 0x18))) -band 0xFF
  $act = (Q (Hx ($va + 0x19))) -band 0xFF
  $det = Str (Hx ($va + 0x20))
  $has = '-'
  if ($gm) { $g = [uint64]::Parse($gm,'HexNumber'); $has = ((Q (Hx ($g + 0x10))) -band 0xFF) }
  '{0}  req={1} active={2} has={3}  det="{4}"' -f (Get-Date -Format 'HH:mm:ss'), $req, $act, $has, $det
  Start-Sleep -Milliseconds 1500
}