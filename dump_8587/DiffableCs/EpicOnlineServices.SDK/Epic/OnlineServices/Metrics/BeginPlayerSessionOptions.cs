namespace Epic.OnlineServices.Metrics;

public struct BeginPlayerSessionOptions
{
	[CompilerGenerated]
	private BeginPlayerSessionOptionsAccountId <AccountId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <DisplayName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private UserControllerType <ControllerType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Utf8String <ServerIp>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Utf8String <GameSessionId>k__BackingField; //Field offset: 0x30

	public BeginPlayerSessionOptionsAccountId AccountId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 20
		[CompilerGenerated]
		 set { } //Length: 23
	}

	public UserControllerType ControllerType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String DisplayName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String GameSessionId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String ServerIp
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public BeginPlayerSessionOptionsAccountId get_AccountId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public UserControllerType get_ControllerType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_DisplayName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_GameSessionId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ServerIp() { }

	[CompilerGenerated]
	public void set_AccountId(BeginPlayerSessionOptionsAccountId value) { }

	[CompilerGenerated]
	public void set_ControllerType(UserControllerType value) { }

	[CompilerGenerated]
	public void set_DisplayName(Utf8String value) { }

	[CompilerGenerated]
	public void set_GameSessionId(Utf8String value) { }

	[CompilerGenerated]
	public void set_ServerIp(Utf8String value) { }

}

