$ErrorActionPreference = 'Stop'

$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
if (-not (Test-Path $vswhere)) { throw 'vswhere.exe not found' }
$vs = & $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if (-not $vs) { throw 'no MSVC x64 toolset installed' }
$vs = ($vs | Select-Object -First 1).Trim()

$msvcRoot = Join-Path $vs 'VC\Tools\MSVC'
if (-not (Test-Path $msvcRoot)) { throw "MSVC tools missing: $msvcRoot" }
$toolset = Get-ChildItem $msvcRoot -Directory | Sort-Object Name -Descending | Select-Object -First 1
if (-not $toolset) { throw "no toolset under $msvcRoot" }

$cl = Join-Path $toolset.FullName 'bin\Hostx64\x64\cl.exe'
if (-not (Test-Path $cl)) { throw "cl.exe missing: $cl" }

$sdk = Join-Path ${env:ProgramFiles(x86)} 'Windows Kits\10'
$incRoot = Join-Path $sdk 'Include'
if (-not (Test-Path $incRoot)) { throw "Windows SDK missing: $sdk" }
$sdkVer = Get-ChildItem $incRoot -Directory |
          Where-Object { $_.Name -match '^10\.' } |
          Sort-Object Name -Descending | Select-Object -First 1
if (-not $sdkVer) { throw "no Windows SDK version under $incRoot" }
$sdkName = $sdkVer.Name

$toolInc = Join-Path $toolset.FullName 'include'
$toolLib = Join-Path $toolset.FullName 'lib\x64'
$ucrtInc = Join-Path $incRoot "$sdkName\ucrt"
$umInc   = Join-Path $incRoot "$sdkName\um"
$shInc   = Join-Path $incRoot "$sdkName\shared"
$ucrtLib = Join-Path $sdk "Lib\$sdkName\ucrt\x64"
$umLib   = Join-Path $sdk "Lib\$sdkName\um\x64"

foreach ($p in @($toolInc, $toolLib, $ucrtInc, $umInc, $ucrtLib, $umLib)) {
    if (-not (Test-Path $p)) { throw "required path missing: $p" }
}

$env:INCLUDE = @($toolInc, $ucrtInc, $umInc, $shInc) -join ';'
$env:LIB     = @($toolLib, $ucrtLib, $umLib) -join ';'
$env:PATH    = (Join-Path $toolset.FullName 'bin\Hostx64\x64') + ';' + $env:PATH

$tmp = Join-Path $env:TEMP 'sx-find-obj'
[System.IO.Directory]::CreateDirectory($tmp) | Out-Null
$out = Join-Path $PSScriptRoot '..\..\build\bin\Release'
[System.IO.Directory]::CreateDirectory($out) | Out-Null
$src = Join-Path $PSScriptRoot 'main.cpp'
$exe = Join-Path $out 'sx-find.exe'
if (-not (Test-Path $src)) { throw "source missing: $src" }
Remove-Item $exe -ErrorAction SilentlyContinue

Write-Host "toolset $($toolset.Name)  sdk $sdkName"
Write-Host "cl $src -> $exe"
& $cl /nologo /std:c++17 /O2 /EHsc /W3 /Fo$tmp\ $src /Fe$exe
if ($LASTEXITCODE -ne 0) { throw "compile failed ($LASTEXITCODE)" }
if (-not (Test-Path $exe)) { throw "no output produced: $exe" }
Write-Host "built $exe"