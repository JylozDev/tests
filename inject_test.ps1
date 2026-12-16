$ErrorActionPreference = 'Stop'
"proc64: $([Environment]::Is64BitProcess)"
Add-Type @"
using System; using System.Runtime.InteropServices;
public static class Inj5 {
  [DllImport("kernel32.dll", SetLastError=true)] public static extern IntPtr OpenProcess(uint a, bool b, int p);
  [DllImport("kernel32.dll", SetLastError=true)] public static extern IntPtr VirtualAllocEx(IntPtr h, IntPtr a, uint s, uint t, uint p);
  [DllImport("kernel32.dll", SetLastError=true)] public static extern bool WriteProcessMemory(IntPtr h, IntPtr a, byte[] b, uint s, out UIntPtr w);
  [DllImport("kernel32.dll", SetLastError=true)] public static extern IntPtr CreateRemoteThread(IntPtr h, IntPtr a, uint s, IntPtr f, IntPtr p, uint c, out uint id);
  [DllImport("kernel32.dll")] public static extern IntPtr GetModuleHandle(string n);
  [DllImport("kernel32.dll", CharSet=CharSet.Unicode)] public static extern IntPtr GetProcAddress(IntPtr m, string n);
  [DllImport("kernel32.dll")] public static extern uint WaitForSingleObject(IntPtr h, uint ms);
}
"@
Get-Process 'ROB RUN' -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Seconds 3
$pl = 'C:\Program Files (x86)\Steam\steamapps\common\Rob Run\ROB RUN_Data\Plugins\x86_64'
$probe = Join-Path $pl 'nxprobe.dll'
Copy-Item 'C:\Users\Administrator\Desktop\test\test\build\bin\Release\EOSSDK-Win64-Shipping.dll' $probe -Force
$log = "$env:LOCALAPPDATA\SingularityX\logs\eos-proxy.log"
$before = (Select-String -Path $log -Pattern 'uncovered export' -EA SilentlyContinue).Count
Start-Process 'C:\Program Files (x86)\Steam\steamapps\common\Rob Run\start_protected_game.exe'
Start-Sleep -Seconds 12
$p = Get-Process 'ROB RUN' -ErrorAction SilentlyContinue | Select-Object -First 1
if (-not $p) { throw 'game not running' }
$h = [Inj5]::OpenProcess(0x1F0FFF, $false, $p.Id)
"handle $h err $([Runtime.InteropServices.Marshal]::GetLastWin32Error())"
$bytes = [Text.Encoding]::Unicode.GetBytes($probe + [char]0)
$mem = [Inj5]::VirtualAllocEx($h, [IntPtr]::Zero, [uint32]$bytes.Length, 0x3000, 0x04)
"mem $mem err $([Runtime.InteropServices.Marshal]::GetLastWin32Error())"
if ($mem -ne [IntPtr]::Zero) {
  $w = [UIntPtr]::Zero
  $ok = [Inj5]::WriteProcessMemory($h, $mem, $bytes, [uint32]$bytes.Length, [ref]$w)
  "wrote $ok err $([Runtime.InteropServices.Marshal]::GetLastWin32Error())"
  $ll = [Inj5]::GetProcAddress([Inj5]::GetModuleHandle('kernel32.dll'), 'LoadLibraryW')
  $tid = 0
  $th = [Inj5]::CreateRemoteThread($h, [IntPtr]::Zero, 0, $ll, $mem, 0, [ref]$tid)
  "thread $th err $([Runtime.InteropServices.Marshal]::GetLastWin32Error())"
  [Inj5]::WaitForSingleObject($th, 8000) | Out-Null
  Start-Sleep -Seconds 15
  $after = (Select-String -Path $log -Pattern 'uncovered export' -EA SilentlyContinue).Count
  "delta $($after - $before)  alive $([bool](Get-Process 'ROB RUN' -EA SilentlyContinue))"
}