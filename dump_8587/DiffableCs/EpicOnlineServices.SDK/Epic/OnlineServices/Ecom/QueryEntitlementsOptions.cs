namespace Epic.OnlineServices.Ecom;

public struct QueryEntitlementsOptions
{
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String[] <EntitlementNames>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private bool <IncludeRedeemed>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <OverrideCatalogNamespace>k__BackingField; //Field offset: 0x18

	public Utf8String[] EntitlementNames
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IncludeRedeemed
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public EpicAccountId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Utf8String OverrideCatalogNamespace
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String[] get_EntitlementNames() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IncludeRedeemed() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_OverrideCatalogNamespace() { }

	[CompilerGenerated]
	public void set_EntitlementNames(Utf8String[] value) { }

	[CompilerGenerated]
	public void set_IncludeRedeemed(bool value) { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

	[CompilerGenerated]
	public void set_OverrideCatalogNamespace(Utf8String value) { }

}

