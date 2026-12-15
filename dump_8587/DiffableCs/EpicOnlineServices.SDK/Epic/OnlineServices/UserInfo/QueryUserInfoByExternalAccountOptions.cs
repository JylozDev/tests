namespace Epic.OnlineServices.UserInfo;

public struct QueryUserInfoByExternalAccountOptions
{
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <ExternalAccountId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ExternalAccountType <AccountType>k__BackingField; //Field offset: 0x10

	public ExternalAccountType AccountType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String ExternalAccountId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public EpicAccountId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ExternalAccountType get_AccountType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ExternalAccountId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	public void set_AccountType(ExternalAccountType value) { }

	[CompilerGenerated]
	public void set_ExternalAccountId(Utf8String value) { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

}

