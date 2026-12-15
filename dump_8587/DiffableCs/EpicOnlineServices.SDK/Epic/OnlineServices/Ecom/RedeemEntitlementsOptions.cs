namespace Epic.OnlineServices.Ecom;

public struct RedeemEntitlementsOptions
{
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String[] <EntitlementIds>k__BackingField; //Field offset: 0x8

	public Utf8String[] EntitlementIds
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
	public Utf8String[] get_EntitlementIds() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	public void set_EntitlementIds(Utf8String[] value) { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

}

