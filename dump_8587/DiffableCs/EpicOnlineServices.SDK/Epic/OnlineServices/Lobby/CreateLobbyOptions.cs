namespace Epic.OnlineServices.Lobby;

public struct CreateLobbyOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <MaxLobbyMembers>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private LobbyPermissionLevel <PermissionLevel>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private bool <PresenceEnabled>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <AllowInvites>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private Utf8String <BucketId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <DisableHostMigration>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <EnableRTCRoom>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	private Nullable<LocalRTCOptions> <LocalRTCOptions>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Utf8String <LobbyId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <EnableJoinById>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <RejoinAfterKickRequiresInvite>k__BackingField; //Field offset: 0x49
	[CompilerGenerated]
	private UInt32[] <AllowedPlatformIds>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <CrossplayOptOut>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private LobbyRTCRoomJoinActionType <RTCRoomJoinActionType>k__BackingField; //Field offset: 0x5C

	public UInt32[] AllowedPlatformIds
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool AllowInvites
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String BucketId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool CrossplayOptOut
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool DisableHostMigration
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool EnableJoinById
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool EnableRTCRoom
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String LobbyId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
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
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public uint MaxLobbyMembers
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public LobbyPermissionLevel PermissionLevel
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool PresenceEnabled
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool RejoinAfterKickRequiresInvite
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
	public UInt32[] get_AllowedPlatformIds() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_AllowInvites() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_BucketId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_CrossplayOptOut() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_DisableHostMigration() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_EnableJoinById() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_EnableRTCRoom() { }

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
	[IsReadOnly]
	public uint get_MaxLobbyMembers() { }

	[CompilerGenerated]
	[IsReadOnly]
	public LobbyPermissionLevel get_PermissionLevel() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_PresenceEnabled() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_RejoinAfterKickRequiresInvite() { }

	[CompilerGenerated]
	[IsReadOnly]
	public LobbyRTCRoomJoinActionType get_RTCRoomJoinActionType() { }

	[CompilerGenerated]
	public void set_AllowedPlatformIds(UInt32[] value) { }

	[CompilerGenerated]
	public void set_AllowInvites(bool value) { }

	[CompilerGenerated]
	public void set_BucketId(Utf8String value) { }

	[CompilerGenerated]
	public void set_CrossplayOptOut(bool value) { }

	[CompilerGenerated]
	public void set_DisableHostMigration(bool value) { }

	[CompilerGenerated]
	public void set_EnableJoinById(bool value) { }

	[CompilerGenerated]
	public void set_EnableRTCRoom(bool value) { }

	[CompilerGenerated]
	public void set_LobbyId(Utf8String value) { }

	[CompilerGenerated]
	public void set_LocalRTCOptions(Nullable<LocalRTCOptions> value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_MaxLobbyMembers(uint value) { }

	[CompilerGenerated]
	public void set_PermissionLevel(LobbyPermissionLevel value) { }

	[CompilerGenerated]
	public void set_PresenceEnabled(bool value) { }

	[CompilerGenerated]
	public void set_RejoinAfterKickRequiresInvite(bool value) { }

	[CompilerGenerated]
	public void set_RTCRoomJoinActionType(LobbyRTCRoomJoinActionType value) { }

}

