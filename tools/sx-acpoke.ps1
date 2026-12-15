<#
  sx-acpoke.ps1 - read the anti-cheat state exactly and force SessionActive.
  Uses ReadProcessMemory/WriteProcessMemory, so no text parsing.
#>
[CmdletBinding()]
param(
  [string] $Sx = 'C:\Users\Administrator\Desktop\test\test\build\bin\Release\sx-find.exe',
  [int] $WaitSec = 240,
  [switch] $Force
)
$ErrorActionPreference = 'Continue'

Add-Type @"
using System;
using System.Runtime.InteropServices;
public class SxMem {
  [DllImport("kernel32.dll", SetLastError=true)] public static extern IntPtr OpenProcess(int a, bool b, int p);
  [DllImport("kernel32.dll", SetLastError=true)] public static extern bool ReadProcessMemory(IntPtr h, IntPtr a, byte[] b, IntPtr s, out IntPtr r);
  [DllImport("kernel32.dll", SetLastError=true)] public static extern bool WriteProcessMemory(IntPtr h, IntPtr a, byte[] b, IntPtr s, out IntPtr r);
  [DllImport("kernel32.dll")] public static extern bool CloseHandle(IntPtr h);
}
"@

$pid_ = (Get-Process 'ROB RUN' -ErrorAction SilentlyContinue | Select-Object -First 1).Id
if (-not $pid_) { 'ROB RUN not running'; return }
$h = [SxMem]::OpenProcess(0x38, $false, $pid_)
if ($h -eq [IntPtr]::Zero) { "OpenProcess failed ($pid_)"; return }
"pid $pid_ handle ok"

function Rb([uint64]$va) {
  $b = New-Object byte[] 1; $r = [IntPtr]::Zero
  if ([SxMem]::ReadProcessMemory($h, [IntPtr][int64]$va, $b, 1, [ref]$r)) { $b[0] } else { -1 }
}
function Rq([uint64]$va) {
  $b = New-Object byte[] 8; $r = [IntPtr]::Zero
  if ([SxMem]::ReadProcessMemory($h, [IntPtr][int64]$va, $b, 8, [ref]$r)) { [BitConverter]::ToUInt64($b,0) } else { [uint64]0 }
}
function Wb([uint64]$va, [byte]$v) {
  $b = @($v); $r = [IntPtr]::Zero
  [SxMem]::WriteProcessMemory($h, [IntPtr][int64]$va, [byte[]]$b, 1, [ref]$r) | Out-Null
}
function Rstr([uint64]$va) {
  $p = Rq $va
  if ($p -le 0x10000) { return '' }
  $len = [int](Rq ($p + 0x10))
  if ($len -le 0 -or $len -gt 400) { return '' }
  $b = New-Object byte[] ($len * 2); $r = [IntPtr]::Zero
  if (-not [SxMem]::ReadProcessMemory($h, [IntPtr][int64]($p + 0x14), $b, $b.Length, [ref]$r)) { return '' }
  (([Text.Encoding]::Unicode.GetString($b)) -split "`0")[0]
}
function Hx([uint64]$v) { '0x{0:X}' -f $v }

function FindKlass([string]$name) {
  $out = & $Sx table 2>$null
  $m = [regex]::Match(($out -join "`n"), 'band=([0-9A-Fa-f]+)-([0-9A-Fa-f]+)')
  if (-not $m.Success) { return $null }
  $lo = [uint64]::Parse($m.Groups[1].Value,'HexNumber'); $hi = [uint64]::Parse($m.Groups[2].Value,'HexNumber')
  $hits = & $Sx findname $name (Hx ($lo - 0x100000000)) (Hx ($hi + 0x100000000)) 2>$null
  $line = $hits | Where-Object { $_.Trim() -match ('^klass=[0-9A-Fa-f]+\s+name="' + $name + '"') } | Where-Object { $_ -match 'ns="Game\.Global\.EpicOnlineServices"' } | Select-Object -First 1
  if (-not $line) { return $null }
  [regex]::Match([string]$line,'klass=([0-9A-Fa-f]+)').Groups[1].Value
}

function FindObj([uint64]$klass) {
  $rows = & $Sx scanobj (Hx $klass) 80 2>$null | Where-Object { $_.Trim() -match '^[0-9A-Fa-f]{16}$' } | ForEach-Object { $_.Trim() }
  foreach ($r in $rows) { $va = [uint64]::Parse($r,'HexNumber'); if ((Rq $va) -eq $klass) { return $va } }
  return 0
}

$deadline = (Get-Date).AddSeconds($WaitSec)
$acK = 0
while ((Get-Date) -lt $deadline -and $acK -eq 0) {
  $k = FindKlass 'EosAntiCheatModel'
  if ($k) { $acK = [uint64]::Parse($k,'HexNumber') } else { Start-Sleep -Seconds 2 }
}
if ($acK -eq 0) { 'no klass'; [SxMem]::CloseHandle($h); return }
$ac = FindObj $acK
if ($ac -eq 0) { 'no instance'; [SxMem]::CloseHandle($h); return }
$gmK = 0; $gm = 0
$k2 = FindKlass 'EosGlobalModel'
if ($k2) { $gmK = [uint64]::Parse($k2,'HexNumber'); $gm = FindObj $gmK }
"ac=$(Hx $ac) gm=$(Hx $gm)"

for ($i = 0; $i -lt 200; $i++) {
  $req = Rb ($ac + 0x18); $act = Rb ($ac + 0x19)
  $has = if ($gm) { Rb ($gm + 0x10) } else { -1 }
  $hvc = if ($gm) { Rb ($gm + 0x11) } else { -1 }
  $det = Rstr ($ac + 0x20)
  if ($Force -and $act -eq 0) { Wb ($ac + 0x19) 1; Wb ($ac + 0x18) 1; $act = 1 }
  '{0}  req={1} active={2} has={3} voice={4}  det="{5}"' -f (Get-Date -Format 'HH:mm:ss'), $req, $act, $has, $hvc, $det
  Start-Sleep -Milliseconds 1000
}
[SxMem]::CloseHandle($h)