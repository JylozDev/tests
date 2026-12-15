namespace Epic.OnlineServices.Ecom;

public struct CopyLastRedeemEntitlementsResultByIndexOptions
{
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <EntitlementIndex>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private RedeemEntitlementsResultListType <ResultType>k__BackingField; //Field offset: 0xC

	public uint EntitlementIndex
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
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

	public RedeemEntitlementsResultListType ResultType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_EntitlementIndex() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public RedeemEntitlementsResultListType get_ResultType() { }

	[CompilerGenerated]
	public void set_EntitlementIndex(uint value) { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

	[CompilerGenerated]
	public void set_ResultType(RedeemEntitlementsResultListType value) { }

}

