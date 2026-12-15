namespace Epic.OnlineServices.Sessions;

public struct CreateSessionModificationOptions
{
	[CompilerGenerated]
	private Utf8String <SessionName>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <BucketId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private uint <MaxPlayers>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <PresenceEnabled>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Utf8String <SessionId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <SanctionsEnabled>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private UInt32[] <AllowedPlatformIds>k__BackingField; //Field offset: 0x38

	public UInt32[] AllowedPlatformIds
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String BucketId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint MaxPlayers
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

	public bool SanctionsEnabled
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String SessionId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String SessionName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public UInt32[] get_AllowedPlatformIds() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_BucketId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_MaxPlayers() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_PresenceEnabled() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_SanctionsEnabled() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_SessionId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_SessionName() { }

	[CompilerGenerated]
	public void set_AllowedPlatformIds(UInt32[] value) { }

	[CompilerGenerated]
	public void set_BucketId(Utf8String value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_MaxPlayers(uint value) { }

	[CompilerGenerated]
	public void set_PresenceEnabled(bool value) { }

	[CompilerGenerated]
	public void set_SanctionsEnabled(bool value) { }

	[CompilerGenerated]
	public void set_SessionId(Utf8String value) { }

	[CompilerGenerated]
	public void set_SessionName(Utf8String value) { }

}

