namespace Epic.OnlineServices.UserInfo;

public struct CopyExternalUserInfoByAccountIdOptions
{
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private EpicAccountId <TargetUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <AccountId>k__BackingField; //Field offset: 0x10

	public Utf8String AccountId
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

	public EpicAccountId TargetUserId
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
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_TargetUserId() { }

	[CompilerGenerated]
	public void set_AccountId(Utf8String value) { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

	[CompilerGenerated]
	public void set_TargetUserId(EpicAccountId value) { }

}

