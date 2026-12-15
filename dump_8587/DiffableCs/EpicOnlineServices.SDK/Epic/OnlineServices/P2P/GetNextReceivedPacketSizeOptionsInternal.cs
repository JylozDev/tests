namespace Epic.OnlineServices.P2P;

internal struct GetNextReceivedPacketSizeOptionsInternal : ISettable<GetNextReceivedPacketSizeOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RequestedChannel; //Field offset: 0x10

	public override void Dispose() { }

	public void Set(ref Nullable<GetNextReceivedPacketSizeOptions>& other) { }

	public override void Set(ref GetNextReceivedPacketSizeOptions other) { }

}

