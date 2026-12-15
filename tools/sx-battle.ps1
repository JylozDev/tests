<#
  sx-battle.ps1 - waits for a battle, then snapshots it.
  peek prints raw bytes after the address. Filter candidates by non-null +0x58
  and confirm the transform klass by name. 0xFFFFFFFF is Int32 -1 in PS 5.1.
#>
[CmdletBinding()]
param(
  [string] $Sx = 'C:\Users\Administrator\Desktop\test\test\build\bin\Release\sx-find.exe',
  [int] $Max = 200,
  [int] $WaitSec = 180
)
$ErrorActionPreference = 'Continue'

function Hx([uint64]$v) { '0x{0:X}' -f $v }

function Q([string]$va) {
  $o = & $Sx peek $va 8 2>$null
  $l = ($o | Where-Object { $_ -match '^[0-9A-Fa-f]{16}\s' } | Select-Object -First 1)
  if (-not $l) { return [uint64]0 }
  $tok = @(($l.Trim() -split '\s+') | Select-Object -Skip 1)
  if ($tok.Count -eq 0) { return [uint64]0 }
  $bytes = New-Object byte[] 8
  for ($i = 0; $i -lt $tok.Count -and $i -lt 8; $i++) { $bytes[$i] = [Convert]::ToByte($tok[$i],16) }
  [BitConverter]::ToUInt64($bytes,0)
}

function D([string]$va) {
  $o = & $Sx peek $va 4 2>$null
  $l = ($o | Where-Object { $_ -match '^[0-9A-Fa-f]{16}\s' } | Select-Object -First 1)
  if (-not $l) { return 0.0 }
  $tok = @(($l.Trim() -split '\s+') | Select-Object -Skip 1)
  if ($tok.Count -lt 4) { return 0.0 }
  $b = New-Object byte[] 4
  for ($i = 0; $i -lt 4; $i++) { $b[$i] = [Convert]::ToByte($tok[$i],16) }
  [BitConverter]::ToSingle($b,0)
}

function FindKlass([string]$name, [string]$ns, [string]$lo2, [string]$hi2) {
  $hits = & $Sx findname $name $lo2 $hi2 2>$null
  $cand = $hits | Where-Object { $_.Trim() -match ('^klass=[0-9A-Fa-f]+\s+name="' + [regex]::Escape($name) + '"') }
  if ($ns) { $cand = $cand | Where-Object { $_ -match ('ns="' + [regex]::Escape($ns) + '"') } }
  $cand | Select-Object -First 1
}

$deadline = (Get-Date).AddSeconds($WaitSec)
$el = $null
while ((Get-Date) -lt $deadline) {
  $out = & $Sx table 2>$null
  $m = [regex]::Match(($out -join "`n"), 'band=([0-9A-Fa-f]+)-([0-9A-Fa-f]+)')
  if ($m.Success) {
    $lo = [uint64]::Parse($m.Groups[1].Value,'HexNumber')
    $hi = [uint64]::Parse($m.Groups[2].Value,'HexNumber')
    $lo2 = Hx ($lo - 0x100000000)
    $hi2 = Hx ($hi + 0x100000000)
    $line = FindKlass 'BattleCharacterModel' 'Models.Models.BattleCharacter' $lo2 $hi2
    if ($line) {
      $k = [regex]::Match([string]$line,'klass=([0-9A-Fa-f]+)').Groups[1].Value
      if ($k) { $el = Hx ([uint64]::Parse($k,'HexNumber')) }
    }
  }
  if ($el) { break }
  Write-Host '.' -NoNewline
  Start-Sleep -Seconds 2
}
Write-Host ''
if (-not $el) { 'timed out waiting for a battle'; return }
"klass $el"

$inst = & $Sx scanobj $el $Max 2>$null
$addrs = $inst | Where-Object { $_.Trim() -match '^[0-9A-Fa-f]{16}$' } | ForEach-Object { $_.Trim() }
"candidates: $($addrs.Count)"

$shown = 0
foreach ($a in $addrs) {
  $va = [uint64]::Parse($a,'HexNumber')
  $t  = Q (Hx ($va + 0x58))
  if ($t -le 0x10000) { continue }
  $nm = (& $Sx name (Hx $t) 2>$null | Where-Object { $_ -match 'klass=' } | Select-Object -First 1)
  $tn = [regex]::Match([string]$nm,'"([^"]+)"').Groups[1].Value
  $shown++
  '{0}  t={1}  [{2}]  x={3:F2} y={4:F2} z={5:F2}' -f (Hx $va), (Hx $t), $tn, (D (Hx ($t + 0x10))), (D (Hx ($t + 0x14))), (D (Hx ($t + 0x18)))
}
"with transform: $shown"