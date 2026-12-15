namespace Epic.OnlineServices.Connect;

public struct QueryProductUserIdMappingsOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ExternalAccountType <AccountIdType_DEPRECATED>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ProductUserId[] <ProductUserIds>k__BackingField; //Field offset: 0x10

	public ExternalAccountType AccountIdType_DEPRECATED
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ProductUserId[] ProductUserIds
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ExternalAccountType get_AccountIdType_DEPRECATED() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId[] get_ProductUserIds() { }

	[CompilerGenerated]
	public void set_AccountIdType_DEPRECATED(ExternalAccountType value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_ProductUserIds(ProductUserId[] value) { }

}

