namespace Epic.OnlineServices.P2P;

public struct PacketQueueInfo
{
	[CompilerGenerated]
	private ulong <IncomingPacketQueueMaxSizeBytes>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ulong <IncomingPacketQueueCurrentSizeBytes>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ulong <IncomingPacketQueueCurrentPacketCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ulong <OutgoingPacketQueueMaxSizeBytes>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ulong <OutgoingPacketQueueCurrentSizeBytes>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ulong <OutgoingPacketQueueCurrentPacketCount>k__BackingField; //Field offset: 0x28

	public ulong IncomingPacketQueueCurrentPacketCount
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ulong IncomingPacketQueueCurrentSizeBytes
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ulong IncomingPacketQueueMaxSizeBytes
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ulong OutgoingPacketQueueCurrentPacketCount
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ulong OutgoingPacketQueueCurrentSizeBytes
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ulong OutgoingPacketQueueMaxSizeBytes
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_IncomingPacketQueueCurrentPacketCount() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_IncomingPacketQueueCurrentSizeBytes() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_IncomingPacketQueueMaxSizeBytes() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_OutgoingPacketQueueCurrentPacketCount() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_OutgoingPacketQueueCurrentSizeBytes() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_OutgoingPacketQueueMaxSizeBytes() { }

	[CompilerGenerated]
	public void set_IncomingPacketQueueCurrentPacketCount(ulong value) { }

	[CompilerGenerated]
	public void set_IncomingPacketQueueCurrentSizeBytes(ulong value) { }

	[CompilerGenerated]
	public void set_IncomingPacketQueueMaxSizeBytes(ulong value) { }

	[CompilerGenerated]
	public void set_OutgoingPacketQueueCurrentPacketCount(ulong value) { }

	[CompilerGenerated]
	public void set_OutgoingPacketQueueCurrentSizeBytes(ulong value) { }

	[CompilerGenerated]
	public void set_OutgoingPacketQueueMaxSizeBytes(ulong value) { }

}

