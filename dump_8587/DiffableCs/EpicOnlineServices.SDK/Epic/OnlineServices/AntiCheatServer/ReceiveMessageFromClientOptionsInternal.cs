namespace Epic.OnlineServices.AntiCheatServer;

internal struct ReceiveMessageFromClientOptionsInternal : ISettable<ReceiveMessageFromClientOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_ClientHandle; //Field offset: 0x8
	private uint m_DataLengthBytes; //Field offset: 0x10
	private IntPtr m_Data; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref ReceiveMessageFromClientOptions other) { }

}

