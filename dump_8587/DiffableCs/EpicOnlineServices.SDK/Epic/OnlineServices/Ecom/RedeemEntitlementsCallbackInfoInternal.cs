namespace Epic.OnlineServices.Ecom;

internal struct RedeemEntitlementsCallbackInfoInternal : ICallbackInfoInternal, IGettable<RedeemEntitlementsCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private uint m_RedeemedEntitlementIdsCount; //Field offset: 0x18
	private uint m_PreviouslyRedeemedEntitlementIdsCount; //Field offset: 0x1C
	private uint m_InvalidEntitlementIdsCount; //Field offset: 0x20

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out RedeemEntitlementsCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

