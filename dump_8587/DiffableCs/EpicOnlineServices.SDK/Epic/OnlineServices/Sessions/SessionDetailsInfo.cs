namespace Epic.OnlineServices.Sessions;

public struct SessionDetailsInfo
{
	[CompilerGenerated]
	private Utf8String <SessionId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <HostAddress>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private uint <NumOpenPublicConnections>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<SessionDetailsSettings> <Settings>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ProductUserId <OwnerUserId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Utf8String <OwnerServerClientId>k__BackingField; //Field offset: 0x48

	public Utf8String HostAddress
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint NumOpenPublicConnections
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String OwnerServerClientId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProductUserId OwnerUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String SessionId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<SessionDetailsSettings> Settings
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 29
		[CompilerGenerated]
		 set { } //Length: 36
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_HostAddress() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_NumOpenPublicConnections() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_OwnerServerClientId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_OwnerUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_SessionId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<SessionDetailsSettings> get_Settings() { }

	[CompilerGenerated]
	public void set_HostAddress(Utf8String value) { }

	[CompilerGenerated]
	public void set_NumOpenPublicConnections(uint value) { }

	[CompilerGenerated]
	public void set_OwnerServerClientId(Utf8String value) { }

	[CompilerGenerated]
	public void set_OwnerUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_SessionId(Utf8String value) { }

	[CompilerGenerated]
	public void set_Settings(Nullable<SessionDetailsSettings> value) { }

}

