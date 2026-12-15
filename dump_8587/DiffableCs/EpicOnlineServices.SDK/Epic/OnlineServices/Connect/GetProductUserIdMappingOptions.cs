namespace Epic.OnlineServices.Connect;

public struct GetProductUserIdMappingOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ExternalAccountType <AccountIdType>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ProductUserId <TargetProductUserId>k__BackingField; //Field offset: 0x10

	public ExternalAccountType AccountIdType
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

	public ProductUserId TargetProductUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ExternalAccountType get_AccountIdType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_TargetProductUserId() { }

	[CompilerGenerated]
	public void set_AccountIdType(ExternalAccountType value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_TargetProductUserId(ProductUserId value) { }

}

