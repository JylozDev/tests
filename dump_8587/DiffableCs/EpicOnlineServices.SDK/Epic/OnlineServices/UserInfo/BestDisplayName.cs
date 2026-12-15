namespace Epic.OnlineServices.UserInfo;

public struct BestDisplayName
{
	[CompilerGenerated]
	private EpicAccountId <UserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <DisplayName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <DisplayNameSanitized>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <Nickname>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private uint <PlatformType>k__BackingField; //Field offset: 0x20

	public Utf8String DisplayName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String DisplayNameSanitized
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String Nickname
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint PlatformType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public EpicAccountId UserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_DisplayName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_DisplayNameSanitized() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Nickname() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_PlatformType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_UserId() { }

	[CompilerGenerated]
	public void set_DisplayName(Utf8String value) { }

	[CompilerGenerated]
	public void set_DisplayNameSanitized(Utf8String value) { }

	[CompilerGenerated]
	public void set_Nickname(Utf8String value) { }

	[CompilerGenerated]
	public void set_PlatformType(uint value) { }

	[CompilerGenerated]
	public void set_UserId(EpicAccountId value) { }

}

