namespace Epic.OnlineServices.P2P;

internal struct ReceivePacketOptionsInternal : IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private uint m_MaxDataSizeBytes; //Field offset: 0x10
	public IntPtr m_RequestedChannel; //Field offset: 0x18

	public ReceivePacketOptionsInternal(ref ReceivePacketOptions other) { }

	public override void Dispose() { }

}

