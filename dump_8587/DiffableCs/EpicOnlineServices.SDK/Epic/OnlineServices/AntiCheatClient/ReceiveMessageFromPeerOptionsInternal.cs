namespace Epic.OnlineServices.AntiCheatClient;

internal struct ReceiveMessageFromPeerOptionsInternal : ISettable<ReceiveMessageFromPeerOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_PeerHandle; //Field offset: 0x8
	private uint m_DataLengthBytes; //Field offset: 0x10
	private IntPtr m_Data; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref ReceiveMessageFromPeerOptions other) { }

}

