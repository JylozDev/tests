namespace System.Net.NetworkInformation;

[MonoTODO("IPv6 support is missing")]
public class Ping : Component, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		public Ping <>4__this; //Field offset: 0x10
		public IPAddress address; //Field offset: 0x18
		public int timeout; //Field offset: 0x20
		public Byte[] buffer; //Field offset: 0x28
		public PingOptions options; //Field offset: 0x30

		public <>c__DisplayClass50_0() { }

		internal PingReply <SendPingAsync>b__0() { }

		internal void <SendPingAsync>b__1(Task<PingReply> t) { }

	}

	private struct cap_user_data_t
	{
		public uint effective; //Field offset: 0x0
		public uint permitted; //Field offset: 0x4
		public uint inheritable; //Field offset: 0x8

	}

	private struct cap_user_header_t
	{
		public uint version; //Field offset: 0x0
		public int pid; //Field offset: 0x4

	}

	private class IcmpMessage
	{
		private Byte[] bytes; //Field offset: 0x10

		public byte Code
		{
			 get { } //Length: 39
		}

		public Byte[] Data
		{
			 get { } //Length: 132
		}

		public ushort Identifier
		{
			 get { } //Length: 60
		}

		public IPStatus IPStatus
		{
			 get { } //Length: 204
		}

		public byte Type
		{
			 get { } //Length: 39
		}

		public IcmpMessage(Byte[] bytes, int offset, int size) { }

		public IcmpMessage(byte type, byte code, ushort identifier, ushort sequence, Byte[] data) { }

		private static ushort ComputeChecksum(Byte[] data) { }

		public byte get_Code() { }

		public Byte[] get_Data() { }

		public ushort get_Identifier() { }

		public IPStatus get_IPStatus() { }

		public byte get_Type() { }

		public Byte[] GetBytes() { }

	}

	private static readonly String[] PingBinPaths; //Field offset: 0x0
	private static readonly string PingBinPath; //Field offset: 0x8
	private static bool canSendPrivileged; //Field offset: 0x10
	private static readonly Byte[] default_buffer; //Field offset: 0x18
	private ushort identifier; //Field offset: 0x28
	private BackgroundWorker worker; //Field offset: 0x30
	private object user_async_state; //Field offset: 0x38
	private CancellationTokenSource cts; //Field offset: 0x40
	[CompilerGenerated]
	private PingCompletedEventHandler PingCompleted; //Field offset: 0x48

	private static Ping() { }

	public Ping() { }

	private string BuildPingArgs(IPAddress address, int timeout, PingOptions options) { }

	private static int capget(ref cap_user_header_t header, ref cap_user_data_t data) { }

	private static void CheckLinuxCapabilities() { }

	protected void OnPingCompleted(PingCompletedEventArgs e) { }

	public PingReply Send(IPAddress address, int timeout, Byte[] buffer, PingOptions options) { }

	public Task<PingReply> SendPingAsync(IPAddress address, int timeout, Byte[] buffer) { }

	public Task<PingReply> SendPingAsync(IPAddress address, int timeout) { }

	public Task<PingReply> SendPingAsync(IPAddress address, int timeout, Byte[] buffer, PingOptions options) { }

	private PingReply SendPrivileged(IPAddress address, int timeout, Byte[] buffer, PingOptions options) { }

	private PingReply SendUnprivileged(IPAddress address, int timeout, Byte[] buffer, PingOptions options) { }

	private override void System.IDisposable.Dispose() { }

}

