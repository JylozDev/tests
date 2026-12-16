$ErrorActionPreference = 'Stop'
Add-Type @"
using System; using System.Runtime.InteropServices;
public static class Launch {
  [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)]
  public struct SI {
    public int cb; public string r, d, t;
    public int x, y, xs, ys, xc, yc, fill, flags;
    public short show, cb2; public IntPtr r2, stdin, stdout, stderr;
  }
  [StructLayout(LayoutKind.Sequential)]
  public struct PI { public IntPtr hProcess, hThread; public int pid, tid; }
  [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
  public static extern bool CreateProcess(string app, string cmd, IntPtr pa, IntPtr ta, bool inherit, uint flags, IntPtr env, string cwd, ref SI si, out PI pi);
  [DllImport("kernel32.dll", SetLastError=true)]
  public static extern IntPtr VirtualAllocEx(IntPtr h, IntPtr a, uint s, uint t, uint p);
  [DllImport("kernel32.dll", SetLastError=true)]
  public static extern bool TerminateProcess(IntPtr h, uint code);
}
"@
$g = 'C:\Program Files (x86)\Steam\steamapps\common\Rob Run'
$exe = Join-Path $g 'ROB RUN.exe'
$si = New-Object Launch+SI
$si.cb = [Runtime.InteropServices.Marshal]::SizeOf($si)
$si.d = 'WinSta0\Default'
$pi = New-Object Launch+PI
$ok = [Launch]::CreateProcess($exe, ('"' + $exe + '"'), [IntPtr]::Zero, [IntPtr]::Zero, $false, 0x4, [IntPtr]::Zero, $g, [ref]$si, [ref]$pi)
"CreateProcess(suspended): $ok err $([Runtime.InteropServices.Marshal]::GetLastWin32Error()) pid $($pi.pid)"
if ($ok) {
  $m = [Launch]::VirtualAllocEx($pi.hProcess, [IntPtr]::Zero, 4096, 0x3000, 0x04)
  "alloc on creator handle: $m err $([Runtime.InteropServices.Marshal]::GetLastWin32Error())"
  Start-Sleep -Seconds 1
  [Launch]::TerminateProcess($pi.hProcess, 0) | Out-Null
  'terminated'
}