namespace Epic.OnlineServices.P2P;

public struct OnIncomingPacketQueueFullInfo : ICallbackInfo
{
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ulong <PacketQueueMaxSizeBytes>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ulong <PacketQueueCurrentSizeBytes>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ProductUserId <OverflowPacketLocalUserId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private byte <OverflowPacketChannel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private uint <OverflowPacketSizeBytes>k__BackingField; //Field offset: 0x24

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public byte OverflowPacketChannel
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProductUserId OverflowPacketLocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint OverflowPacketSizeBytes
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ulong PacketQueueCurrentSizeBytes
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ulong PacketQueueMaxSizeBytes
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[CompilerGenerated]
	[IsReadOnly]
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public byte get_OverflowPacketChannel() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_OverflowPacketLocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_OverflowPacketSizeBytes() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_PacketQueueCurrentSizeBytes() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_PacketQueueMaxSizeBytes() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_OverflowPacketChannel(byte value) { }

	[CompilerGenerated]
	public void set_OverflowPacketLocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_OverflowPacketSizeBytes(uint value) { }

	[CompilerGenerated]
	public void set_PacketQueueCurrentSizeBytes(ulong value) { }

	[CompilerGenerated]
	public void set_PacketQueueMaxSizeBytes(ulong value) { }

}

