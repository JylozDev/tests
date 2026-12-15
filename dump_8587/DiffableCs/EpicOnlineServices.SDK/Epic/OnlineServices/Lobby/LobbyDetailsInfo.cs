namespace Epic.OnlineServices.Lobby;

public struct LobbyDetailsInfo
{
	[CompilerGenerated]
	private Utf8String <LobbyId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId <LobbyOwnerUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private LobbyPermissionLevel <PermissionLevel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private uint <AvailableSlots>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private uint <MaxMembers>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <AllowInvites>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private Utf8String <BucketId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <AllowHostMigration>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <RTCRoomEnabled>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private bool <AllowJoinById>k__BackingField; //Field offset: 0x2A
	[CompilerGenerated]
	private bool <RejoinAfterKickRequiresInvite>k__BackingField; //Field offset: 0x2B
	[CompilerGenerated]
	private bool <PresenceEnabled>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private UInt32[] <AllowedPlatformIds>k__BackingField; //Field offset: 0x30

	public UInt32[] AllowedPlatformIds
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool AllowHostMigration
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool AllowInvites
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool AllowJoinById
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public uint AvailableSlots
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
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

	public Utf8String LobbyId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ProductUserId LobbyOwnerUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint MaxMembers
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
		 get { } //Length: 95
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

	public bool RTCRoomEnabled
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public UInt32[] get_AllowedPlatformIds() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_AllowHostMigration() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_AllowInvites() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_AllowJoinById() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_AvailableSlots() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_BucketId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_LobbyId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LobbyOwnerUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_MaxMembers() { }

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
	public bool get_RTCRoomEnabled() { }

	[CompilerGenerated]
	public void set_AllowedPlatformIds(UInt32[] value) { }

	[CompilerGenerated]
	public void set_AllowHostMigration(bool value) { }

	[CompilerGenerated]
	public void set_AllowInvites(bool value) { }

	[CompilerGenerated]
	public void set_AllowJoinById(bool value) { }

	[CompilerGenerated]
	public void set_AvailableSlots(uint value) { }

	[CompilerGenerated]
	public void set_BucketId(Utf8String value) { }

	[CompilerGenerated]
	public void set_LobbyId(Utf8String value) { }

	[CompilerGenerated]
	public void set_LobbyOwnerUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_MaxMembers(uint value) { }

	[CompilerGenerated]
	public void set_PermissionLevel(LobbyPermissionLevel value) { }

	[CompilerGenerated]
	public void set_PresenceEnabled(bool value) { }

	[CompilerGenerated]
	public void set_RejoinAfterKickRequiresInvite(bool value) { }

	[CompilerGenerated]
	public void set_RTCRoomEnabled(bool value) { }

}

