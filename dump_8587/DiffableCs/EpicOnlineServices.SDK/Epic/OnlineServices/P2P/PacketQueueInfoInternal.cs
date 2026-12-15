namespace Epic.OnlineServices.P2P;

internal struct PacketQueueInfoInternal : IGettable<PacketQueueInfo>
{
	private ulong m_IncomingPacketQueueMaxSizeBytes; //Field offset: 0x0
	private ulong m_IncomingPacketQueueCurrentSizeBytes; //Field offset: 0x8
	private ulong m_IncomingPacketQueueCurrentPacketCount; //Field offset: 0x10
	private ulong m_OutgoingPacketQueueMaxSizeBytes; //Field offset: 0x18
	private ulong m_OutgoingPacketQueueCurrentSizeBytes; //Field offset: 0x20
	private ulong m_OutgoingPacketQueueCurrentPacketCount; //Field offset: 0x28

	public override void Get(out PacketQueueInfo other) { }

}

