//Type is in global namespace

internal static class Interop
{
	public static class Kernel32
	{

		internal static int ReadFile(SafeHandle handle, Byte* bytes, int numBytesToRead, out int numBytesRead, IntPtr mustBeZero) { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	public static class Libraries
	{
		internal const string Advapi32 = "advapi32.dll"; //Field offset: 0x0
		internal const string CompressionNative = "clrcompression.dll"; //Field offset: 0x0
		internal const string Wtsapi32 = "wtsapi32.dll"; //Field offset: 0x0
		internal const string Ws2_32 = "ws2_32.dll"; //Field offset: 0x0
		internal const string Wldap32 = "wldap32.dll"; //Field offset: 0x0
		internal const string WinMM = "winmm.dll"; //Field offset: 0x0
		internal const string WinHttp = "winhttp.dll"; //Field offset: 0x0
		internal const string WebSocket = "websocket.dll"; //Field offset: 0x0
		internal const string Version = "version.dll"; //Field offset: 0x0
		internal const string User32 = "user32.dll"; //Field offset: 0x0
		internal const string SspiCli = "sspicli.dll"; //Field offset: 0x0
		internal const string Shell32 = "shell32.dll"; //Field offset: 0x0
		internal const string Secur32 = "secur32.dll"; //Field offset: 0x0
		internal const string MsQuic = "msquic.dll"; //Field offset: 0x0
		internal const string PerfCounter = "perfcounter.dll"; //Field offset: 0x0
		internal const string Ole32 = "ole32.dll"; //Field offset: 0x0
		internal const string Odbc32 = "odbc32.dll"; //Field offset: 0x0
		internal const string NtDll = "ntdll.dll"; //Field offset: 0x0
		internal const string NCrypt = "ncrypt.dll"; //Field offset: 0x0
		internal const string Mswsock = "mswsock.dll"; //Field offset: 0x0
		internal const string Kernel32 = "kernel32.dll"; //Field offset: 0x0
		internal const string IpHlpApi = "iphlpapi.dll"; //Field offset: 0x0
		internal const string HttpApi = "httpapi.dll"; //Field offset: 0x0
		internal const string Gdi32 = "gdi32.dll"; //Field offset: 0x0
		internal const string CryptUI = "cryptui.dll"; //Field offset: 0x0
		internal const string Crypt32 = "crypt32.dll"; //Field offset: 0x0
		internal const string BCrypt = "BCrypt.dll"; //Field offset: 0x0
		internal const string OleAut32 = "oleaut32.dll"; //Field offset: 0x0
		internal const string HostPolicy = "hostpolicy.dll"; //Field offset: 0x0

	}


}

