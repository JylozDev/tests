namespace Epic.OnlineServices.AntiCheatClient;

internal struct ReceiveMessageFromServerOptionsInternal : ISettable<ReceiveMessageFromServerOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_DataLengthBytes; //Field offset: 0x4
	private IntPtr m_Data; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref ReceiveMessageFromServerOptions other) { }

}

