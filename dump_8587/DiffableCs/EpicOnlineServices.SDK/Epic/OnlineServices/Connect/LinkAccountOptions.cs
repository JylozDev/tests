namespace Epic.OnlineServices.Connect;

public struct LinkAccountOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ContinuanceToken <ContinuanceToken>k__BackingField; //Field offset: 0x8

	public ContinuanceToken ContinuanceToken
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ContinuanceToken get_ContinuanceToken() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	public void set_ContinuanceToken(ContinuanceToken value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

}

