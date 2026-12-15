namespace Epic.OnlineServices.P2P;

internal struct SetPacketQueueSizeOptionsInternal : ISettable<SetPacketQueueSizeOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private ulong m_IncomingPacketQueueMaxSizeBytes; //Field offset: 0x8
	private ulong m_OutgoingPacketQueueMaxSizeBytes; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref SetPacketQueueSizeOptions other) { }

}

