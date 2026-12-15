namespace Epic.OnlineServices.Sessions;

public struct SessionDetailsSettings
{
	[CompilerGenerated]
	private Utf8String <BucketId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <NumPublicConnections>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private bool <AllowJoinInProgress>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private OnlineSessionPermissionLevel <PermissionLevel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <InvitesAllowed>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private bool <SanctionsEnabled>k__BackingField; //Field offset: 0x15
	[CompilerGenerated]
	private UInt32[] <AllowedPlatformIds>k__BackingField; //Field offset: 0x18

	public UInt32[] AllowedPlatformIds
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool AllowJoinInProgress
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
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool InvitesAllowed
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public uint NumPublicConnections
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public OnlineSessionPermissionLevel PermissionLevel
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool SanctionsEnabled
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
	public bool get_AllowJoinInProgress() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_BucketId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_InvitesAllowed() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_NumPublicConnections() { }

	[CompilerGenerated]
	[IsReadOnly]
	public OnlineSessionPermissionLevel get_PermissionLevel() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_SanctionsEnabled() { }

	[CompilerGenerated]
	public void set_AllowedPlatformIds(UInt32[] value) { }

	[CompilerGenerated]
	public void set_AllowJoinInProgress(bool value) { }

	[CompilerGenerated]
	public void set_BucketId(Utf8String value) { }

	[CompilerGenerated]
	public void set_InvitesAllowed(bool value) { }

	[CompilerGenerated]
	public void set_NumPublicConnections(uint value) { }

	[CompilerGenerated]
	public void set_PermissionLevel(OnlineSessionPermissionLevel value) { }

	[CompilerGenerated]
	public void set_SanctionsEnabled(bool value) { }

}

