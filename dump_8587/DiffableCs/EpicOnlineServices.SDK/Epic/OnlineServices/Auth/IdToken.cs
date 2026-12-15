namespace Epic.OnlineServices.Auth;

public struct IdToken
{
	[CompilerGenerated]
	private EpicAccountId <AccountId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <JsonWebToken>k__BackingField; //Field offset: 0x8

	public EpicAccountId AccountId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Utf8String JsonWebToken
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_AccountId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_JsonWebToken() { }

	[CompilerGenerated]
	public void set_AccountId(EpicAccountId value) { }

	[CompilerGenerated]
	public void set_JsonWebToken(Utf8String value) { }

}

