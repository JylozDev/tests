namespace Epic.OnlineServices.P2P;

internal struct OnIncomingPacketQueueFullInfoInternal : ICallbackInfoInternal, IGettable<OnIncomingPacketQueueFullInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private ulong m_PacketQueueMaxSizeBytes; //Field offset: 0x8
	private ulong m_PacketQueueCurrentSizeBytes; //Field offset: 0x10
	private IntPtr m_OverflowPacketLocalUserId; //Field offset: 0x18
	private byte m_OverflowPacketChannel; //Field offset: 0x20
	private uint m_OverflowPacketSizeBytes; //Field offset: 0x24

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out OnIncomingPacketQueueFullInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

