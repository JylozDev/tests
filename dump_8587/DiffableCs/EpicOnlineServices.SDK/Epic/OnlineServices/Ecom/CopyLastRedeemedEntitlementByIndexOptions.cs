namespace Epic.OnlineServices.Ecom;

public struct CopyLastRedeemedEntitlementByIndexOptions
{
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <RedeemedEntitlementIndex>k__BackingField; //Field offset: 0x8

	public EpicAccountId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public uint RedeemedEntitlementIndex
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_RedeemedEntitlementIndex() { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

	[CompilerGenerated]
	public void set_RedeemedEntitlementIndex(uint value) { }

}

