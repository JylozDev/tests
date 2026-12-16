$ErrorActionPreference = 'Stop'
$sys = "$env:PROGRAMDATA\EasyAntiCheat_EOS\EasyAntiCheat_EOS.sys"
if (-not (Test-Path $sys)) { throw "missing $sys" }
$q = (& sc.exe query EasyAntiCheat_EOSSys 2>$null | Out-String)
if ($q -match '1060') {
  & sc.exe create EasyAntiCheat_EOSSys type= kernel start= demand error= normal binPath= ('"' + $sys + '"') | Out-Null
  & sc.exe start EasyAntiCheat_EOSSys | Out-Null
  Start-Sleep -Seconds 2
  $q = (& sc.exe query EasyAntiCheat_EOSSys 2>$null | Out-String)
}
if ($q -notmatch 'STATE\s*:\s*4') { throw 'driver not running' }
'driver: RUNNING'

$live = 'C:\Program Files (x86)\Steam\steamapps\common\Rob Run\ROB RUN_Data\Plugins\x86_64\EOSSDK-Win64-Shipping.dll'
if ((Get-Item $live).Length -lt 1000000) {
  'note: proxy is deployed - EAC will reject it (E-0904). Run .\deploy.ps1 -Stock to play.'
}
Start-Process 'C:\Program Files (x86)\Steam\steamapps\common\Rob Run\start_protected_game.exe'