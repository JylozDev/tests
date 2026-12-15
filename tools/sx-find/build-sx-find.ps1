$ErrorActionPreference = 'Stop'

$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
if (-not (Test-Path -LiteralPath $vswhere)) { throw 'vswhere.exe not found' }
$vs = & $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if (-not $vs) { throw 'no MSVC x64 toolset installed' }
$vs = ($vs | Select-Object -First 1).Trim()

$vcvars = Join-Path $vs 'VC\Auxiliary\Build\vcvars64.bat'
if (-not (Test-Path -LiteralPath $vcvars)) { throw "vcvars64.bat missing: $vcvars" }

$tmp = Join-Path $env:TEMP ('sxfind-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $tmp -Force | Out-Null
$envTxt = Join-Path $tmp 'msvc-env.txt'
& cmd.exe /c "call `"$vcvars`" >nul 2>&1 && set > `"$envTxt`""
if (-not (Test-Path -LiteralPath $envTxt)) { throw "environment dump failed: $envTxt" }
$envText = Get-Content -LiteralPath $envTxt -Raw
if ($envText -notmatch '(?m)^INCLUDE=' -or $envText -notmatch '(?m)^LIB=') {
    throw 'vcvars produced no INCLUDE/LIB'
}
foreach ($line in ($envText -split "`r?`n")) {
    if ($line -match '^([^=]+)=(.*)$') {
        $key = $Matches[1]; $value = $Matches[2]
        if ($key -match '^(PATH|INCLUDE|LIB|LIBPATH|VCINSTALLDIR|VCToolsInstallDir|VCToolsVersion|VSINSTALLDIR|WindowsSdkDir|WindowsSDKVersion|UniversalCRTSdkDir|UCRTVersion)$') {
            Set-Item -Path ("Env:" + $key) -Value $value
        }
    }
}
if (-not (Get-Command cl.exe -ErrorAction SilentlyContinue)) { throw 'cl.exe not on PATH' }

$out = Join-Path $PSScriptRoot '..\..\build\bin\Release'
[System.IO.Directory]::CreateDirectory($out) | Out-Null
$src = Join-Path $PSScriptRoot 'main.cpp'
$exe = Join-Path $out 'sx-find.exe'
if (-not (Test-Path -LiteralPath $src)) { throw "source missing: $src" }
Remove-Item -LiteralPath $exe -ErrorAction SilentlyContinue

Write-Host "toolset $($env:VCToolsVersion)  sdk $($env:WindowsSDKVersion.Trim())"
Write-Host "cl $src -> $exe"
& cl.exe /nologo /std:c++20 /O2 /EHsc /W3 /utf-8 /Fo"$tmp\" "$src" /Fe"$exe"
if ($LASTEXITCODE -ne 0) { throw "compile failed ($LASTEXITCODE)" }
if (-not (Test-Path -LiteralPath $exe)) { throw "no output produced: $exe" }
Remove-Item -LiteralPath $tmp -Recurse -Force -ErrorAction SilentlyContinue
Write-Host "built $exe"
