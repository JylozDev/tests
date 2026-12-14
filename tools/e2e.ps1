<#
  e2e.ps1 ??? phase 1 acceptance walk over a synthetic Steam library.

  Builds nothing. Assumes build\bin\<Config>\ exists. Creates a throwaway steam
  root, drives the real binaries through the real pipe, and asserts:
    - host handshake + status (STOCK)
    - shim resolves the fixture and prints JSON (exit 0)
    - shim fails loudly with exit 4 once the EAC directory is gone
    - shutdown frame stops the host
#>
[CmdletBinding()]
param([ValidateSet('Debug','Release')] [string] $Config = 'Debug')

$ErrorActionPreference = 'Continue'   # native tools write diagnostics to stderr
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location (Join-Path $root '..')

$bin = Join-Path (Get-Location) "build\bin\$Config"
$core = Join-Path $bin 'sx-core.exe'
$shim = Join-Path $bin 'sx-shim.exe'
$cli  = Join-Path $bin 'sx-cli.exe'
foreach ($exe in @($core, $shim, $cli)) {
    if (-not (Test-Path $exe)) { throw "missing $exe ??? run .\build.ps1 -Config $Config first" }
}

$fails = 0
function Step([string] $name, [scriptblock] $body) {
    try {
        $result = & $body
        $ok = ($result -eq $true)
        Write-Host ("  {0}  {1}" -f $(if ($ok) { 'PASS' } else { 'FAIL' }), $name)
        if (-not $ok) { $script:fails++ }
        return $ok
    } catch {
        Write-Host "  FAIL  $name ??? $_"
        $script:fails++
        return $false
    }
}

# --- fixture ---------------------------------------------------------------
$sandbox = 'e2e-' + [guid]::NewGuid().ToString('N').Substring(0, 8)
$steam = Join-Path ([System.IO.Path]::GetTempPath()) ('sxroot-' + [guid]::NewGuid().ToString('N').Substring(0, 8))
$apps = Join-Path $steam 'steamapps'
$game = Join-Path $apps 'common\RobRun'
$win64 = Join-Path $game 'Binaries\Win64'
$eac = Join-Path $win64 'EasyAntiCheat'
foreach ($dir in @($apps, (Join-Path $apps 'common'), $game, (Join-Path $game 'Binaries'), $win64, $eac)) {
    New-Item -ItemType Directory -Force -Path $dir | Out-Null
}

# minimal x64 PE header so fingerprinting succeeds
$pe = [byte[]]::new(1024)
$pe[0] = 0x4D; $pe[1] = 0x5A
[BitConverter]::GetBytes([uint32]0x80).CopyTo($pe, 0x3C)
[System.Text.Encoding]::ASCII.GetBytes("PE`0`0").CopyTo($pe, 0x80)
[BitConverter]::GetBytes([uint16]0x8664).CopyTo($pe, 0x84)
[BitConverter]::GetBytes([uint32]0x5F5E1000).CopyTo($pe, 0x88)
[BitConverter]::GetBytes([uint16]0x20B).CopyTo($pe, 0x98)
[BitConverter]::GetBytes([uint32]0x40000).CopyTo($pe, 0xD0)
[System.IO.File]::WriteAllBytes((Join-Path $win64 'RobRun-Win64-Shipping.exe'), $pe)
Set-Content -Path (Join-Path $win64 'EOSSDK-Win64-Shipping.dll') -Value 'MZ fake sdk' -NoNewline
Set-Content -Path (Join-Path $apps 'appmanifest_4262460.acf') -Value "`"AppState`"`r`n{`r`n  `"appid`" `"4262460`"`r`n  `"installdir`" `"RobRun`"`r`n}"
foreach ($f in 'EasyAntiCheat_EOS_Setup.exe','EasyAntiCheat_EOS.exe','EasyAntiCheat_EOS.sys','EasyAntiCheat_EOS.service') {
    Set-Content -Path (Join-Path $eac $f) -Value 'fake' -NoNewline
}

$coreLog = Join-Path $steam 'core.out'
$coreErr = Join-Path $steam 'core.err'
$coreProc = $null
try {
    # --- host --------------------------------------------------------------
    $coreProc = Start-Process $core -ArgumentList '--sandbox', $sandbox -RedirectStandardOutput $coreLog -RedirectStandardError $coreErr -PassThru -NoNewWindow
    $ready = $false
    for ($i = 0; $i -lt 50 -and -not $ready; $i++) {
        Start-Sleep -Milliseconds 100
        $ready = (Test-Path $coreLog) -and ((Get-Content $coreLog -ErrorAction SilentlyContinue) -match '^READY ')
    }
    Step 'host announces READY' { $ready }

    Step 'status reports STOCK' {
        $out = & $cli status --sandbox $sandbox 2>&1 | Out-String
        ($LASTEXITCODE -eq 0) -and ($out -match 'STOCK')
    }

    Step 'shim resolves fixture (json, exit 0)' {
        $out = & $shim --resolve --json --sandbox $sandbox --steam-root $steam 2>&1 | Out-String
        ($LASTEXITCODE -eq 0) -and ($out -match 'RobRun-Win64-Shipping.exe') -and ($out -match 'packKey')
    }

    Step 'eac dir missing -> exit 4 with diagnostics' {
        Rename-Item -Path $eac -NewName 'EasyAntiCheat_gone'
        $out = & $shim --resolve --sandbox $sandbox --steam-root $steam 2>&1 | Out-String
        $code = $LASTEXITCODE
        Rename-Item -Path (Join-Path $win64 'EasyAntiCheat_gone') -NewName 'EasyAntiCheat'
        ($code -eq 4) -and ($out -match 'SHAPE VALIDATION FAILED')
    }

    Step 'unknown appid -> exit 3' {
        & $shim --resolve --appid 999999 --steam-root $steam *> $null
        $LASTEXITCODE -eq 3
    }

    Step 'shutdown frame stops host' {
        & $cli shutdown --sandbox $sandbox *> $null
        if ($LASTEXITCODE -ne 0) { return $false }
        $coreProc.WaitForExit(10000)
        $coreProc.HasExited
    }
}
finally {
    if ($coreProc -and -not $coreProc.HasExited) { $coreProc.Kill() }
    Remove-Item -Recurse -Force $steam -ErrorAction SilentlyContinue
}

Write-Host ""
if ($fails -gt 0) { Write-Host "$fails step(s) failed"; exit 1 }
Write-Host 'e2e green'


