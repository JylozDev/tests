namespace Epic.OnlineServices.UserInfo;

public struct ExternalUserInfo
{
	[CompilerGenerated]
	private ExternalAccountType <AccountType>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <AccountId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <DisplayName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <DisplayNameSanitized>k__BackingField; //Field offset: 0x18

	public Utf8String AccountId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ExternalAccountType AccountType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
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

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_AccountId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ExternalAccountType get_AccountType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_DisplayName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_DisplayNameSanitized() { }

	[CompilerGenerated]
	public void set_AccountId(Utf8String value) { }

	[CompilerGenerated]
	public void set_AccountType(ExternalAccountType value) { }

	[CompilerGenerated]
	public void set_DisplayName(Utf8String value) { }

	[CompilerGenerated]
	public void set_DisplayNameSanitized(Utf8String value) { }

}

