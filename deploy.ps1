param([switch]$Stock)
$ErrorActionPreference = 'Stop'
$root = (Get-Location).Path
$game = 'C:\Program Files (x86)\Steam\steamapps\common\Rob Run'
$plugin = Join-Path $game 'ROB RUN_Data\Plugins\x86_64'
$live = Join-Path $plugin 'EOSSDK-Win64-Shipping.dll'
$orig = Join-Path $plugin 'EOSSDK-Win64-Shipping_orig.dll'
if (-not (Test-Path $orig)) { throw '_orig.dll missing in Plugins' }

if ($Stock) {
  Copy-Item $orig $live -Force
  "stock SDK restored: $((Get-Item $live).Length) bytes"
  'launch with .\play.ps1'
  return
}

$new = Join-Path $root 'build\bin\Release\EOSSDK-Win64-Shipping.dll'
if (-not (Test-Path $new)) { throw 'build output missing' }
if (Test-Path $live) { Rename-Item $live ($live + '.old-' + (Get-Date -Format 'HHmmss')) -Force }
Copy-Item $new $live -Force
"deployed proxy: $((Get-Item $live).Length) bytes"
'WARNING: the EAC agent rejects this build as an unknown file version.'
'Launching it via start_protected_game fails with E-0904. Use -Stock to play.'