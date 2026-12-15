namespace Epic.OnlineServices.Connect;

public struct TransferDeviceIdAccountOptions
{
	[CompilerGenerated]
	private ProductUserId <PrimaryLocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId <LocalDeviceUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ProductUserId <ProductUserIdToPreserve>k__BackingField; //Field offset: 0x10

	public ProductUserId LocalDeviceUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProductUserId PrimaryLocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ProductUserId ProductUserIdToPreserve
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalDeviceUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_PrimaryLocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_ProductUserIdToPreserve() { }

	[CompilerGenerated]
	public void set_LocalDeviceUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_PrimaryLocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_ProductUserIdToPreserve(ProductUserId value) { }

}

