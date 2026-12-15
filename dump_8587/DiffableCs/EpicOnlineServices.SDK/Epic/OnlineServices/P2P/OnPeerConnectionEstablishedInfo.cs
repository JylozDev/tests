namespace Epic.OnlineServices.P2P;

public struct OnPeerConnectionEstablishedInfo : ICallbackInfo
{
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ProductUserId <RemoteUserId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<SocketId> <SocketId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ConnectionEstablishedType <ConnectionType>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private NetworkConnectionType <NetworkType>k__BackingField; //Field offset: 0x44

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ConnectionEstablishedType ConnectionType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public NetworkConnectionType NetworkType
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
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ConnectionEstablishedType get_ConnectionType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public NetworkConnectionType get_NetworkType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_RemoteUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<SocketId> get_SocketId() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_ConnectionType(ConnectionEstablishedType value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_NetworkType(NetworkConnectionType value) { }

	[CompilerGenerated]
	public void set_RemoteUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_SocketId(Nullable<SocketId> value) { }

}

