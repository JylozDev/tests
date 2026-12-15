namespace Epic.OnlineServices.Ecom;

public struct QueryOwnershipTokenOptions
{
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String[] <CatalogItemIds>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <CatalogNamespace>k__BackingField; //Field offset: 0x10

	public Utf8String[] CatalogItemIds
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String CatalogNamespace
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
	public Utf8String[] get_CatalogItemIds() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_CatalogNamespace() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	public void set_CatalogItemIds(Utf8String[] value) { }

	[CompilerGenerated]
	public void set_CatalogNamespace(Utf8String value) { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

}

