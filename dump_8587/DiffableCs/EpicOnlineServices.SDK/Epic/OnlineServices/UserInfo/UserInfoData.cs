namespace Epic.OnlineServices.UserInfo;

public struct UserInfoData
{
	[CompilerGenerated]
	private EpicAccountId <UserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <Country>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <DisplayName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <PreferredLanguage>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Utf8String <Nickname>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Utf8String <DisplayNameSanitized>k__BackingField; //Field offset: 0x28

	public Utf8String Country
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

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

	public Utf8String PreferredLanguage
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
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
	public Utf8String get_Country() { }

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
	public Utf8String get_PreferredLanguage() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_UserId() { }

	[CompilerGenerated]
	public void set_Country(Utf8String value) { }

	[CompilerGenerated]
	public void set_DisplayName(Utf8String value) { }

	[CompilerGenerated]
	public void set_DisplayNameSanitized(Utf8String value) { }

	[CompilerGenerated]
	public void set_Nickname(Utf8String value) { }

	[CompilerGenerated]
	public void set_PreferredLanguage(Utf8String value) { }

	[CompilerGenerated]
	public void set_UserId(EpicAccountId value) { }

}

