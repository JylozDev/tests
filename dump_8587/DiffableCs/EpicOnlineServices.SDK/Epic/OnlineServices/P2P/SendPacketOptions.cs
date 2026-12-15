namespace Epic.OnlineServices.P2P;

public struct SendPacketOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId <RemoteUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Nullable<SocketId> <SocketId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private byte <Channel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ArraySegment<Byte> <Data>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <AllowDelayedDelivery>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private PacketReliability <Reliability>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private bool <DisableAutoAcceptConnection>k__BackingField; //Field offset: 0x58

	public bool AllowDelayedDelivery
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public byte Channel
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ArraySegment<Byte> Data
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public bool DisableAutoAcceptConnection
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public PacketReliability Reliability
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProductUserId RemoteUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<SocketId> SocketId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 29
		[CompilerGenerated]
		 set { } //Length: 36
	}

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_AllowDelayedDelivery() { }

	[CompilerGenerated]
	[IsReadOnly]
	public byte get_Channel() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ArraySegment<Byte> get_Data() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_DisableAutoAcceptConnection() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public PacketReliability get_Reliability() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_RemoteUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<SocketId> get_SocketId() { }

	[CompilerGenerated]
	public void set_AllowDelayedDelivery(bool value) { }

	[CompilerGenerated]
	public void set_Channel(byte value) { }

	[CompilerGenerated]
	public void set_Data(ArraySegment<Byte> value) { }

	[CompilerGenerated]
	public void set_DisableAutoAcceptConnection(bool value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_Reliability(PacketReliability value) { }

	[CompilerGenerated]
	public void set_RemoteUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_SocketId(Nullable<SocketId> value) { }

}

