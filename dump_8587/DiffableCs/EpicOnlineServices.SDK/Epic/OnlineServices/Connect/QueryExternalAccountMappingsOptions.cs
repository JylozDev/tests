namespace Epic.OnlineServices.Connect;

public struct QueryExternalAccountMappingsOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ExternalAccountType <AccountIdType>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String[] <ExternalAccountIds>k__BackingField; //Field offset: 0x10

	public ExternalAccountType AccountIdType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String[] ExternalAccountIds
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
	public ExternalAccountType get_AccountIdType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String[] get_ExternalAccountIds() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	public void set_AccountIdType(ExternalAccountType value) { }

	[CompilerGenerated]
	public void set_ExternalAccountIds(Utf8String[] value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

}

