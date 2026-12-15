namespace Epic.OnlineServices.Ecom;

public struct RedeemEntitlementsCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private Result <ResultCode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private uint <RedeemedEntitlementIdsCount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private uint <PreviouslyRedeemedEntitlementIdsCount>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private uint <InvalidEntitlementIdsCount>k__BackingField; //Field offset: 0x20

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint InvalidEntitlementIdsCount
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
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint PreviouslyRedeemedEntitlementIdsCount
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public uint RedeemedEntitlementIdsCount
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Result ResultCode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	[CompilerGenerated]
	[IsReadOnly]
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_InvalidEntitlementIdsCount() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_PreviouslyRedeemedEntitlementIdsCount() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_RedeemedEntitlementIdsCount() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Result get_ResultCode() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_InvalidEntitlementIdsCount(uint value) { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

	[CompilerGenerated]
	public void set_PreviouslyRedeemedEntitlementIdsCount(uint value) { }

	[CompilerGenerated]
	public void set_RedeemedEntitlementIdsCount(uint value) { }

	[CompilerGenerated]
	public void set_ResultCode(Result value) { }

}

