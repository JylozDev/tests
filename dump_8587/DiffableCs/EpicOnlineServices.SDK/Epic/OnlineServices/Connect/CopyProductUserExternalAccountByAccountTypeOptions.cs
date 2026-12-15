namespace Epic.OnlineServices.Connect;

public struct CopyProductUserExternalAccountByAccountTypeOptions
{
	[CompilerGenerated]
	private ProductUserId <TargetUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ExternalAccountType <AccountIdType>k__BackingField; //Field offset: 0x8

	public ExternalAccountType AccountIdType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProductUserId TargetUserId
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
	public ProductUserId get_TargetUserId() { }

	[CompilerGenerated]
	public void set_AccountIdType(ExternalAccountType value) { }

	[CompilerGenerated]
	public void set_TargetUserId(ProductUserId value) { }

}

