<#
  build.ps1 ??? Singularity-X reference build driver.

  Why not CMake / .vcxproj: the reference image carries only an MSVC
  BuildTools instance (no CMake, no dotnet).  This script locates the VS
  instance with vswhere, enters the dev shell and drives cl.exe/lib.exe from
  a manifest.  Same compiler and flags a .vcxproj would emit, zero
  third-party build dependencies.

  Usage:
    .\build.ps1                 # Release, all C++ targets
    .\build.ps1 -Config Debug
    .\build.ps1 -Target sx-cli  # single target
    .\build.ps1 -Clean
#>
[CmdletBinding()]
param(
    [ValidateSet('Debug','Release')] [string] $Config = 'Release',
    [string[]] $Target = @('sx-core','sx-shim','sx-cli','eos-proxy'),
    [switch] $Clean,
    [switch] $UiIfPossible
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Push-Location $root
try {
    $transcript = Join-Path $root 'build.log'
    try { Start-Transcript -Path $transcript -Force | Out-Null } catch { }
    $buildDir = Join-Path $root 'build'
    $objDir   = Join-Path $buildDir "obj\$Config"
    $binDir   = Join-Path $buildDir "bin\$Config"

    if ($Clean -and (Test-Path $buildDir)) { Remove-Item -Recurse -Force $buildDir }
    foreach ($d in @($objDir, $binDir)) { New-Item -ItemType Directory -Force -Path $d | Out-Null }

    # ---- toolchain discovery -------------------------------------------------
    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    if (-not (Test-Path $vswhere)) { throw "vswhere.exe not found at $vswhere. Install VS 2022 with the C++ workload." }
    $vsPath = & $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
    if (-not $vsPath) { throw 'No VS installation with the MSVC x64 toolset was found.' }
    $devShell = Join-Path $vsPath 'Common7\Tools\Launch-VsDevShell.ps1'
    if (Test-Path $devShell) {
        Import-Module (Join-Path $vsPath 'Common7\Tools\Microsoft.VisualStudio.DevShell.dll') -ErrorAction SilentlyContinue
        if (Get-Command Enter-VsDevShell -ErrorAction SilentlyContinue) {
            Enter-VsDevShell -VsInstallPath $vsPath -SkipAutomaticLocation -DevCmdArguments '-arch=x64 -host_arch=x64' | Out-Null
        } else {
            & $devShell -VsInstallPath $vsPath -SkipAutomaticLocation -DevCmdArguments '-arch=x64 -host_arch=x64' | Out-Null
        }
    }
    $cl  = (Get-Command cl.exe   -ErrorAction SilentlyContinue).Source
    $lib = (Get-Command lib.exe  -ErrorAction SilentlyContinue).Source
    $link = (Get-Command link.exe -ErrorAction SilentlyContinue).Source
    if (-not $cl)  { throw 'cl.exe not on PATH after dev-shell activation.' }
    if (-not $lib) { throw 'lib.exe not on PATH after dev-shell activation.' }
    if (-not $link) { throw 'link.exe not on PATH after dev-shell activation.' }

    # ---- flags ---------------------------------------------------------------
    $cflags = @(
        '/nologo','/c','/std:c++20','/utf-8','/EHsc','/W4','/permissive-',
        '/Zc:__cplusplus','/Zc:preprocessor','/DUNICODE','/D_UNICODE',
        '/DWIN32_LEAN_AND_MEAN','/DNOMINMAX','/D_CRT_SECURE_NO_WARNINGS',
        "/I$root\core\include", "/I$root\mem\include", "/I$root\build\proxy", "/Fd$objDir\sx.pdb"
    )
    if ($Config -eq 'Release') {
        $cflags += @('/O2','/GL','/MD','/DNDEBUG'); $lflags = @('/LTCG','/OPT:REF','/OPT:ICF')
    } else {
        $cflags += @('/Od','/MDd','/DDEBUG','/RTC1','/Zi'); $lflags = @('/DEBUG')
    }


    # ---- manifest ------------------------------------------------------------
    $libSources = @(
        'core\src\result.cpp','core\src\win32.cpp','core\src\strings.cpp','core\src\sha256.cpp',
        'core\src\paths.cpp','core\src\log.cpp','core\src\store.cpp','core\src\config.cpp',
        'core\src\journal.cpp','core\src\buildhash.cpp','core\src\wire.cpp','core\src\messages.cpp',
        'core\src\pipe.cpp','core\src\discovery.cpp','core\src\status.cpp','core\src\probe.cpp',
        'core\src\setup.cpp',
        'mem\src\process.cpp','mem\src\modules.cpp','features\src\scanner.cpp','tools\sx-core\handle.cpp'
    )
    $entrypoints = [ordered]@{
        'sx-core' = 'tools\sx-core\main.cpp'
        'sx-shim' = 'shims\sx-shim\main.cpp'
        'sx-cli'  = 'tools\sx-cli\main.cpp'
        'eos-proxy' = 'eos\proxy\proxy.cpp'
        'nx-stub' = 'nx\stub.cpp'
        'sx-eac-service' = 'eac\service.cpp'
    }

    # ---- compile core --------------------------------------------------------
    # Native tools report through stderr; 'Continue' keeps the pipeline alive and
    # the exit code is authoritative.
    $ErrorActionPreference = 'Continue'
    $failures = [System.Collections.Generic.List[string]]::new()
    $coreObjs = [System.Collections.Generic.List[string]]::new()
    foreach ($src in $libSources) {
        $obj = Join-Path $objDir (($src -replace '[\\/]','_') -replace '\.cpp$','.obj')
        $coreObjs.Add($obj)
        & $cl @cflags "/Fo$obj" "/Tp$src" 2>&1 |
            ForEach-Object { if ($_ -match 'error C\d{4}|error LNK|fatal error') { Write-Host "  $_" } }
        if ($LASTEXITCODE -ne 0) { $failures.Add($src) }
    }
    if ($failures.Count -gt 0) { throw "Compilation failed in: $($failures -join ', ')" }

    # ---- static lib ----------------------------------------------------------
    $sxlib = Join-Path $objDir 'sx-core.lib'
    & $lib /nologo "/OUT:$sxlib" @coreObjs 2>&1 | ForEach-Object { Write-Host "  lib: $_" }
    if ($LASTEXITCODE -ne 0 -or -not (Test-Path $sxlib)) { throw 'lib.exe did not produce sx-core.lib' }

    # ---- compile + link entrypoints -----------------------------------------
    $libs  = @('kernel32.lib','advapi32.lib','ole32.lib','shell32.lib','user32.lib','psapi.lib',
               'shlwapi.lib','bcrypt.lib')
    $built = @()
    foreach ($t in $Target) {
        $src = $entrypoints[$t]
        if (-not $src) { throw "unknown target '$t'" }
        $obj = Join-Path $objDir (($src -replace '[\\/]','_') -replace '\.cpp$','.obj')
        & $cl @cflags "/Fo$obj" "/Tp$src" 2>&1 |
            ForEach-Object { if ($_ -match 'error C\d{4}|error LNK|fatal error') { Write-Host "  $_" } }
        if ($LASTEXITCODE -ne 0) { $failures.Add($src); continue }

        if ($t -eq 'eos-proxy') {
            $dll = Join-Path $binDir 'EOSSDK-Win64-Shipping.dll'
            $def = Join-Path $root 'build\proxy\exports.def'
            $asm = Join-Path $root 'build\proxy\thunks.asm'
            if (-not (Test-Path $def) -or -not (Test-Path $asm)) {
                throw 'missing generated proxy files - run tools\genproxy.ps1'
            }
            $ml = (Get-Command ml64.exe -ErrorAction SilentlyContinue).Source
            if (-not $ml) { throw 'ml64.exe not found' }
            $asmObj = Join-Path $objDir 'proxy_thunks.obj'
            & $ml /nologo /c "/Fo$asmObj" $asm 2>&1 |
                ForEach-Object { if ($_ -match 'error A|fatal error') { Write-Host "  $_" } }
            if ($LASTEXITCODE -ne 0) { $failures.Add('proxy thunks'); continue }
            $rc = (Get-Command rc.exe -ErrorAction SilentlyContinue).Source
            if (-not $rc) { throw 'rc.exe not found' }
            $res = Join-Path $objDir 'proxy_version.res'
            & $rc /nologo /fo $res (Join-Path $root 'eos\proxy\proxy.rc') 2>&1 | ForEach-Object { Write-Host "  rc: $_" }
            if ($LASTEXITCODE -ne 0 -or -not (Test-Path $res)) { $failures.Add('proxy resource'); continue }
            & $link /nologo '/DLL' '/SUBSYSTEM:WINDOWS' "/DEF:$def" @lflags "/OUT:$dll" $obj $asmObj $res $sxlib @libs 2>&1 |
                ForEach-Object { if ($_ -match 'error LNK|fatal error|unresolved') { Write-Host "  $_" } }
            if ($LASTEXITCODE -ne 0 -or -not (Test-Path $dll)) { $failures.Add("link:$t"); continue }
            $built += $dll
            Write-Host "  built $dll"
            continue
        }

        $exe = Join-Path $binDir "$t.exe"
        & $link /nologo '/SUBSYSTEM:CONSOLE' @lflags "/OUT:$exe" $obj $sxlib @libs 2>&1 |
            ForEach-Object { if ($_ -match 'error LNK|fatal error|unresolved') { Write-Host "  $_" } }
        if ($LASTEXITCODE -ne 0 -or -not (Test-Path $exe)) { $failures.Add("link:$t"); continue }
        $built += $exe
        Write-Host "  built $exe"
    }
    if ($failures.Count -gt 0) { throw "Build failed: $($failures -join ', ')" }

    @(
        "Singularity-X build ($Config)"
        "utc: $([DateTime]::UtcNow.ToString('o'))"
        "outputs:"
        ($built | ForEach-Object { "  $_" })
    ) -join "`r`n" | Out-File -Encoding utf8 (Join-Path $buildDir 'BUILDINFO.txt')

    if ($UiIfPossible) {
        if (Get-Command dotnet -ErrorAction SilentlyContinue) {
            Push-Location (Join-Path $root 'ui'); try { & dotnet build -c $Config -v m } finally { Pop-Location }
        } else { Write-Warning 'dotnet SDK absent - skipping Avalonia UI (source still shipped).' }
    }
    Write-Host "OK: $($built.Count) target(s) -> $binDir"
}
finally {
    try { Stop-Transcript | Out-Null } catch { }
    Pop-Location
}




