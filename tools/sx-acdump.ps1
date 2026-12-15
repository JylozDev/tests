param([string]$Sx='C:\Users\Administrator\Desktop\test\test\build\bin\Release\sx-find.exe')
$ErrorActionPreference='Continue'
Add-Type @"
using System;using System.Runtime.InteropServices;
public class M {
 [DllImport("kernel32.dll")] public static extern IntPtr OpenProcess(int a,bool b,int p);
 [DllImport("kernel32.dll")] public static extern bool ReadProcessMemory(IntPtr h,IntPtr a,byte[] b,IntPtr s,out IntPtr r);
}
"@
function Hx([uint64]$v){'0x{0:X}' -f $v}
function ReadBytes([uint64]$va,[int]$n){$b=New-Object byte[] $n;$r=[IntPtr]::Zero;if([M]::ReadProcessMemory($h,[IntPtr][int64]$va,$b,$n,[ref]$r)){$b}else{$null}}
function ReadQword([uint64]$va){$b=ReadBytes $va 8;if($b){[BitConverter]::ToUInt64($b,0)}else{[uint64]0}}
$p=(Get-Process 'ROB RUN' -EA SilentlyContinue|Select-Object -First 1).Id
if(-not $p){'not running';return}
$h=[M]::OpenProcess(0x38,$false,$p)
$out=& $Sx table 2>$null
$m=[regex]::Match(($out -join "`n"),'band=([0-9A-Fa-f]+)-([0-9A-Fa-f]+)')
if(-not $m.Success){'no band';return}
$lo=[uint64]::Parse($m.Groups[1].Value,'HexNumber');$hi=[uint64]::Parse($m.Groups[2].Value,'HexNumber')
$hits=& $Sx findname 'EosGlobalModel' (Hx ($lo-0x100000000)) (Hx ($hi+0x100000000)) 2>$null
$ks=@($hits|Where-Object{$_ -match 'name="EosGlobalModel"'}|ForEach-Object{[regex]::Match($_,'klass=([0-9A-Fa-f]+)').Groups[1].Value}|Where-Object{$_}|Select-Object -Unique)
"candidates: $($ks.Count)"
$gm=0;$k=0
foreach($kc in $ks){
  $kv=[uint64]::Parse($kc,'HexNumber')
  $rows=& $Sx scanobj (Hx $kv) 120 2>$null|Where-Object{$_.Trim() -match '^[0-9A-Fa-f]{16}$'}|ForEach-Object{$_.Trim()}
  foreach($r in $rows){$v=[uint64]::Parse($r,'HexNumber');if((ReadQword $v) -eq $kv){$gm=$v;$k=$kv;break}}
  if($gm){break}
}
"klass=$(Hx $k) gm=$(Hx $gm)"
if($gm){
  $b=ReadBytes ($gm+0x08) 40
  ($b|ForEach-Object{'{0:X2}' -f $_}) -join ' '
  "has={0} voice={1} unavail={2} syscfg=0x{3:X}" -f [int]$b[8],[int]$b[9],[int]$b[10],[BitConverter]::ToUInt32($b,12)
}