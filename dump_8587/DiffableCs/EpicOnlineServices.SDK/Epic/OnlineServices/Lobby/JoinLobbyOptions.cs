namespace Epic.OnlineServices.Lobby;

public struct JoinLobbyOptions
{
	[CompilerGenerated]
	private LobbyDetails <LobbyDetailsHandle>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private bool <PresenceEnabled>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<LocalRTCOptions> <LocalRTCOptions>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <CrossplayOptOut>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private LobbyRTCRoomJoinActionType <RTCRoomJoinActionType>k__BackingField; //Field offset: 0x34

	public bool CrossplayOptOut
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public LobbyDetails LobbyDetailsHandle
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

	public bool PresenceEnabled
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public LobbyRTCRoomJoinActionType RTCRoomJoinActionType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_CrossplayOptOut() { }

	[CompilerGenerated]
	[IsReadOnly]
	public LobbyDetails get_LobbyDetailsHandle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<LocalRTCOptions> get_LocalRTCOptions() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_PresenceEnabled() { }

	[CompilerGenerated]
	[IsReadOnly]
	public LobbyRTCRoomJoinActionType get_RTCRoomJoinActionType() { }

	[CompilerGenerated]
	public void set_CrossplayOptOut(bool value) { }

	[CompilerGenerated]
	public void set_LobbyDetailsHandle(LobbyDetails value) { }

	[CompilerGenerated]
	public void set_LocalRTCOptions(Nullable<LocalRTCOptions> value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_PresenceEnabled(bool value) { }

	[CompilerGenerated]
	public void set_RTCRoomJoinActionType(LobbyRTCRoomJoinActionType value) { }

}

