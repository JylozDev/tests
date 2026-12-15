namespace Epic.OnlineServices.Sessions;

public struct JoinSessionOptions
{
	[CompilerGenerated]
	private Utf8String <SessionName>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private SessionDetails <SessionHandle>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <PresenceEnabled>k__BackingField; //Field offset: 0x18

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

	public SessionDetails SessionHandle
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
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_PresenceEnabled() { }

	[CompilerGenerated]
	[IsReadOnly]
	public SessionDetails get_SessionHandle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_SessionName() { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_PresenceEnabled(bool value) { }

	[CompilerGenerated]
	public void set_SessionHandle(SessionDetails value) { }

	[CompilerGenerated]
	public void set_SessionName(Utf8String value) { }

}

