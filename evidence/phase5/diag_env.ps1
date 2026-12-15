$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$vs = (& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath | Select-Object -First 1).Trim()
"vs=$vs"
$vcvars = Join-Path $vs 'VC\Auxiliary\Build\vcvars64.bat'
"vcvars=$vcvars exists=$(Test-Path -LiteralPath $vcvars)"
$tmp = Join-Path $env:TEMP ('sxfinddiag-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $tmp -Force | Out-Null
$envTxt = Join-Path $tmp 'msvc-env.txt'
& cmd.exe /c "call `"$vcvars`" >nul 2>&1 && set > `"$envTxt`""
"envTxt exists=$(Test-Path -LiteralPath $envTxt) size=$((Get-Item -LiteralPath $envTxt -ErrorAction SilentlyContinue).Length)"
$envText = Get-Content -LiteralPath $envTxt -Raw
foreach ($k in 'PATH','INCLUDE','LIB','VCToolsInstallDir','VCToolsVersion','WindowsSDKVersion','VCINSTALLDIR') {
  $m = [regex]::Match($envText, "(?m)^$k=(.*)$")
  if ($m.Success) { "DUMP $k len=$($m.Groups[1].Value.Length) head=$($m.Groups[1].Value.Substring(0,[Math]::Min(200,$m.Groups[1].Value.Length)))" } else { "DUMP $k MISSING" }
}
foreach ($line in ($envText -split "`r?`n")) {
    if ($line -match '^([^=]+)=(.*)$' -and
        $Matches[1] -match '^(PATH|INCLUDE|LIB|LIBPATH|VCINSTALLDIR|VCToolsInstallDir|VCToolsVersion|VSINSTALLDIR|WindowsSdkDir|WindowsSDKVersion|UniversalCRTSdkDir|UCRTVersion)$') {
        Set-Item -Path ("Env:" + $Matches[1]) -Value $Matches[2]
    }
}
"after: VCToolsInstallDir=$env:VCToolsInstallDir"
"after: PATH len=$($env:PATH.Length) hasMSVC=$($env:PATH -match 'VC\Tools\MSVC')"
"cl test: $(Test-Path -LiteralPath (Join-Path $env:VCToolsInstallDir 'bin\Hostx64\x64\cl.exe'))"
"get-command: $((Get-Command cl.exe -ErrorAction SilentlyContinue).Source)"
Remove-Item -LiteralPath $tmp -Recurse -Force -ErrorAction SilentlyContinue
