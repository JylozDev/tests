namespace Epic.OnlineServices.P2P;

public struct SetPacketQueueSizeOptions
{
	[CompilerGenerated]
	private ulong <IncomingPacketQueueMaxSizeBytes>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ulong <OutgoingPacketQueueMaxSizeBytes>k__BackingField; //Field offset: 0x8

	public ulong IncomingPacketQueueMaxSizeBytes
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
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
	public ulong get_IncomingPacketQueueMaxSizeBytes() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_OutgoingPacketQueueMaxSizeBytes() { }

	[CompilerGenerated]
	public void set_IncomingPacketQueueMaxSizeBytes(ulong value) { }

	[CompilerGenerated]
	public void set_OutgoingPacketQueueMaxSizeBytes(ulong value) { }

}

