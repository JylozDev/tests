<#
  probe-real.ps1 - live-install probe against ROB RUN.

  Resolves the real install, launches it through sx-core, and reads the game's
  own Player.log to classify how far the boot got:
    - SteamAPI init succeeded
    - EOS platform authorized
    - EAC client init (fails until the phase 3 service stub exists)

  Exits 0 when resolve + launch + Steam init pass; the EAC line is reported,
  not failed, so this stays meaningful across phases.
#>
[CmdletBinding()]
param([ValidateSet('Debug','Release')] [string] $Config = 'Debug', [int] $WaitSeconds = 45)

$ErrorActionPreference = 'Continue'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location (Join-Path $root '..')

$bin = Join-Path (Get-Location) "build\bin\$Config"
$core = Join-Path $bin 'sx-core.exe'
$shim = Join-Path $bin 'sx-shim.exe'
$cli  = Join-Path $bin 'sx-cli.exe'
$log  = Join-Path $env:USERPROFILE 'AppData\LocalLow\Kefir\ROB RUN\Player.log'
$sandbox = 'probe-' + [guid]::NewGuid().ToString('N').Substring(0, 6)

$fails = 0
function Step([string] $name, [scriptblock] $body) {
    $ok = $false
    try { $ok = (& $body) -eq $true } catch { Write-Host "  FAIL  $name - $_"; $script:fails++; return }
    Write-Host ("  {0}  {1}" -f $(if ($ok) { 'PASS' } else { 'FAIL' }), $name)
    if (-not $ok) { $script:fails++ }
}

$coreProc = $null
$gameProc = $null
try {
    $resolve = & $shim --resolve --json 2>$null | Out-String
    Step 'live install resolves' { ($LASTEXITCODE -eq 0) -and ($resolve -match '"profile":"unity"') -and ($resolve -match 'ROB RUN\.exe') }

    $before = 0   # the player rotates Player.log on start, so a tail read is enough

    $coreProc = Start-Process $core -ArgumentList '--sandbox', $sandbox -RedirectStandardOutput core.out -RedirectStandardError core.err -PassThru -NoNewWindow
    Start-Sleep -Seconds 2
    # launch in a clean environment: the host injects the app id itself
    $env:SteamAppId = $null; $env:SteamGameId = $null
    & $shim --sandbox $sandbox *> launch.out
    Step 'launch request accepted' { $LASTEXITCODE -eq 0 }
    $launchedPid = 0
    if ((Get-Content launch.out -Raw -ErrorAction SilentlyContinue) -match 'launched pid (\d+)') {
        $launchedPid = [int]$Matches[1]
    }
    Step 'launch reported a pid' { $launchedPid -gt 0 }

    $gameProc = $null
    for ($i = 0; $i -lt 40 -and -not $gameProc; $i++) {
        Start-Sleep -Milliseconds 500
        $gameProc = Get-Process -Name 'ROB RUN' -ErrorAction SilentlyContinue | Select-Object -First 1
    }
    Step 'game process alive' { $null -ne $gameProc }
    Start-Sleep -Seconds $WaitSeconds

    $text = ''
    if (Test-Path $log) {
        # Unity holds the log open while running, so retry a shared copy briefly
        $snapshot = Join-Path $env:TEMP ('sx-plog-' + [guid]::NewGuid().ToString('N') + '.log')
        for ($i = 0; $i -lt 20 -and -not (Test-Path $snapshot); $i++) {
            & "$env:SystemRoot\System32\cmd.exe" /c "copy /y `"$log`" `"$snapshot`" >nul 2>nul"
            if (-not (Test-Path $snapshot)) { Start-Sleep -Milliseconds 500 }
        }
        if (Test-Path $snapshot) {
            $text = (@(Get-Content $snapshot -Tail 400 -ErrorAction SilentlyContinue) -join "`n")
            Remove-Item $snapshot -ErrorAction SilentlyContinue
        }
    }
    Step 'Steam init passed' { $text.Length -gt 0 -and $text -notmatch 'SteamInitializationError' }
    Step 'EOS authorized' { $text -match 'Successfully authorized' }
    if ($text -match 'AntiCheatInitializationFailed') {
        Write-Host '  INFO  EAC client init failed (expected until phase 3)'
    }
    Step 'host still tracks the pid' {
        $out = & $cli status --sandbox $sandbox 2>$null | Out-String
        $LASTEXITCODE -eq 0 -and $launchedPid -gt 0 -and $out -match ('game pid:\s+' + $launchedPid)
    }
}
finally {
    & $cli shutdown --sandbox $sandbox *> $null
    if ($gameProc -and -not $gameProc.HasExited) { $gameProc.Kill() }
    Start-Sleep -Milliseconds 800
    if ($coreProc -and -not $coreProc.HasExited) { $coreProc.Kill() }
    Remove-Item core.out, core.err -ErrorAction SilentlyContinue
}

Write-Host ''
if ($fails -gt 0) { Write-Host "$fails step(s) failed"; exit 1 }
Write-Host 'real probe green'
