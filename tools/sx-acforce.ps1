param([string]$Sx='C:\Users\Administrator\Desktop\test\test\build\bin\Release\sx-find.exe')
$ErrorActionPreference='Continue'
Add-Type @"
using System;using System.Runtime.InteropServices;
public class MX {
 [DllImport("kernel32.dll")] public static extern IntPtr OpenProcess(int a,bool b,int p);
 [DllImport("kernel32.dll")] public static extern bool ReadProcessMemory(IntPtr h,IntPtr a,byte[] b,IntPtr s,out IntPtr r);
 [DllImport("kernel32.dll")] public static extern bool WriteProcessMemory(IntPtr h,IntPtr a,byte[] b,IntPtr s,out IntPtr r);
}
"@
function Hx([uint64]$v){'0x{0:X}' -f $v}
function RB([uint64]$va,[int]$n){$b=New-Object byte[] $n;$r=[IntPtr]::Zero;if([MX]::ReadProcessMemory($h,[IntPtr][int64]$va,$b,$n,[ref]$r)){$b}else{$null}}
function RQ([uint64]$va){$b=RB $va 8;if($b){[BitConverter]::ToUInt64($b,0)}else{[uint64]0}}
function WB([uint64]$va,[byte[]]$v){$r=[IntPtr]::Zero;[void][MX]::WriteProcessMemory($h,[IntPtr][int64]$va,$v,$v.Length,[ref]$r)}

$log = Join-Path $env:LOCALAPPDATA 'SingularityX\logs\eos-proxy.log'
Clear-Content $log -ErrorAction SilentlyContinue

# 1. wait until the assembly is loaded
$h=[IntPtr]::Zero
for($i=0;$i -lt 120;$i++){
  $p=(Get-Process 'ROB RUN' -ErrorAction SilentlyContinue|Select-Object -First 1).Id
  if($p){
    if($h -eq [IntPtr]::Zero){$h=[MX]::OpenProcess(0x38,$false,$p)}
    $o=(& $Sx table 2>&1) -join "`n"
    if($o -match 'band='){ break }
  }
  Write-Host -NoNewline '.'
  Start-Sleep 2
}
Write-Host ''
if($h -eq [IntPtr]::Zero){'no process';return}
if($o -notmatch 'band='){'assembly never loaded';return}
"ready pid=$p"

# 2. find a live EosAntiCheatModel (queue pointer at +0x10)
$ac=0
for($i=0;$i -lt 90;$i++){
  $o=(& $Sx table 2>&1) -join "`n"
  $m=[regex]::Match($o,'band=([0-9A-Fa-f]+)-([0-9A-Fa-f]+)')
  if($m.Success){
    $lo=[uint64]::Parse($m.Groups[1].Value,'HexNumber');$hi=[uint64]::Parse($m.Groups[2].Value,'HexNumber')
    $hits=(& $Sx findname 'EosAntiCheatModel' (Hx ($lo-0x100000000)) (Hx ($hi+0x100000000)) 2>&1) -join "`n"
    $l=[regex]::Match($hits,'klass=([0-9A-Fa-f]+)\s+name="EosAntiCheatModel"')
    if($l.Success){
      $kv=[uint64]::Parse($l.Groups[1].Value,'HexNumber')
      $rows=(& $Sx scanobj (Hx $kv) 300 2>&1)|Where-Object{$_.Trim() -match '^[0-9A-Fa-f]{16}$'}|ForEach-Object{$_.Trim()}
      foreach($r in $rows){
        $v=[uint64]::Parse($r,'HexNumber')
        if((RQ $v) -ne $kv){continue}
        if((RQ ($v+0x10)) -le 0x10000){continue}
        $ac=$v;break
      }
    }
  }
  if($ac){break}
  Write-Host -NoNewline ':'
  Start-Sleep 2
}
Write-Host ''
if(-not $ac){'no live object';return}
"ac $(Hx $ac)"

# 3. force the flags and watch
for($i=0;$i -lt 45;$i++){
  WB ($ac+0x18) @(1); WB ($ac+0x19) @(1)
  Start-Sleep 2
  Get-Content $log -Tail 20 -ErrorAction SilentlyContinue |
    Where-Object { $_ -notmatch '^!!' } |
    Select-String 'PollStatus|Protect body|BeginSession entered' |
    Select-Object -Last 1 |
    ForEach-Object { "{0}  {1}" -f (Get-Date -Format 'HH:mm:ss'), $_.Line.Trim() }
}