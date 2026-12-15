namespace Epic.OnlineServices.Lobby;

public struct JoinRTCRoomOptions
{
	[CompilerGenerated]
	private Utf8String <LobbyId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Nullable<LocalRTCOptions> <LocalRTCOptions>k__BackingField; //Field offset: 0x10

	public Utf8String LobbyId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<LocalRTCOptions> LocalRTCOptions
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_LobbyId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<LocalRTCOptions> get_LocalRTCOptions() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	public void set_LobbyId(Utf8String value) { }

	[CompilerGenerated]
	public void set_LocalRTCOptions(Nullable<LocalRTCOptions> value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

}

