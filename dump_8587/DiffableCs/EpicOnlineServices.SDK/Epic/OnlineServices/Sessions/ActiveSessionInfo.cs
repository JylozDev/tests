namespace Epic.OnlineServices.Sessions;

public struct ActiveSessionInfo
{
	[CompilerGenerated]
	private Utf8String <SessionName>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private OnlineSessionState <State>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<SessionDetailsInfo> <SessionDetails>k__BackingField; //Field offset: 0x18

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<SessionDetailsInfo> SessionDetails
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 53
		[CompilerGenerated]
		 set { } //Length: 60
	}

	public Utf8String SessionName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public OnlineSessionState State
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<SessionDetailsInfo> get_SessionDetails() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_SessionName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public OnlineSessionState get_State() { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_SessionDetails(Nullable<SessionDetailsInfo> value) { }

	[CompilerGenerated]
	public void set_SessionName(Utf8String value) { }

	[CompilerGenerated]
	public void set_State(OnlineSessionState value) { }

}

