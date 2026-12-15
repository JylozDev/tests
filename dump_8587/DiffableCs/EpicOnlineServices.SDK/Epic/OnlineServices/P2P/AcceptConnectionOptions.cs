namespace Epic.OnlineServices.P2P;

public struct AcceptConnectionOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId <RemoteUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Nullable<SocketId> <SocketId>k__BackingField; //Field offset: 0x10

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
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
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_RemoteUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<SocketId> get_SocketId() { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_RemoteUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_SocketId(Nullable<SocketId> value) { }

}

