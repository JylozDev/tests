namespace Epic.OnlineServices.Connect;

public struct GetExternalAccountMappingsOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ExternalAccountType <AccountIdType>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <TargetExternalUserId>k__BackingField; //Field offset: 0x10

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

	public Utf8String TargetExternalUserId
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
	public Utf8String get_TargetExternalUserId() { }

	[CompilerGenerated]
	public void set_AccountIdType(ExternalAccountType value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_TargetExternalUserId(Utf8String value) { }

}

