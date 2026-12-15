namespace Epic.OnlineServices.Ecom;

internal struct QueryEntitlementTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryEntitlementTokenCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_EntitlementToken; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out QueryEntitlementTokenCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

