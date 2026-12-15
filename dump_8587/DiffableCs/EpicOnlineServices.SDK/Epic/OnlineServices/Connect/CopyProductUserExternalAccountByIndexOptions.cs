namespace Epic.OnlineServices.Connect;

public struct CopyProductUserExternalAccountByIndexOptions
{
	[CompilerGenerated]
	private ProductUserId <TargetUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <ExternalAccountInfoIndex>k__BackingField; //Field offset: 0x8

	public uint ExternalAccountInfoIndex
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
	public uint get_ExternalAccountInfoIndex() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_TargetUserId() { }

	[CompilerGenerated]
	public void set_ExternalAccountInfoIndex(uint value) { }

	[CompilerGenerated]
	public void set_TargetUserId(ProductUserId value) { }

}

