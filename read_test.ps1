$ErrorActionPreference = 'Stop'
Add-Type @"
using System; using System.Runtime.InteropServices;
public static class InjA {
  [DllImport("kernel32.dll", SetLastError=true)] public static extern IntPtr OpenProcess(uint a, bool b, int p);
  [DllImport("ntdll.dll")] public static extern int NtQueryInformationProcess(IntPtr h, int cls, ref int buf, int len, out int ret);
  [DllImport("ntdll.dll")] public static extern int NtReadVirtualMemory(IntPtr h, IntPtr a, byte[] b, IntPtr s, out IntPtr w);
}
"@
$g = Get-Process 'ROB RUN' -ErrorAction SilentlyContinue | Select-Object -First 1
if (-not $g) { throw 'game not running' }
$h = [InjA]::OpenProcess(0x0410, $false, $g.Id)
"handle $h"
$pbi = 0; $ret = 0
$st = [InjA]::NtQueryInformationProcess($h, 61, [ref]$pbi, 4, [ref]$ret)
"protection query status 0x$('{0:X8}' -f $st) level $pbi"
$buf = New-Object byte[] 16; $w = [IntPtr]::Zero
$st2 = [InjA]::NtReadVirtualMemory($h, [IntPtr]::new([int64]0x140000000), $buf, [IntPtr]16, [ref]$w)
"ntread status 0x$('{0:X8}' -f $st2) first2 $([char]$buf[0])$([char]$buf[1])"