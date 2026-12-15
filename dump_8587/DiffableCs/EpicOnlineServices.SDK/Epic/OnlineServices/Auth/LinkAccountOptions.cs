namespace Epic.OnlineServices.Auth;

public struct LinkAccountOptions
{
	[CompilerGenerated]
	private LinkAccountFlags <LinkAccountFlags>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ContinuanceToken <ContinuanceToken>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x10

	public ContinuanceToken ContinuanceToken
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LinkAccountFlags LinkAccountFlags
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public EpicAccountId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ContinuanceToken get_ContinuanceToken() { }

	[CompilerGenerated]
	[IsReadOnly]
	public LinkAccountFlags get_LinkAccountFlags() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	public void set_ContinuanceToken(ContinuanceToken value) { }

	[CompilerGenerated]
	public void set_LinkAccountFlags(LinkAccountFlags value) { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

}

