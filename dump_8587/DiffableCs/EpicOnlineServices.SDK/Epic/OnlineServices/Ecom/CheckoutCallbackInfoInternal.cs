namespace Epic.OnlineServices.Ecom;

internal struct CheckoutCallbackInfoInternal : ICallbackInfoInternal, IGettable<CheckoutCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_TransactionId; //Field offset: 0x18
	private IntPtr m_CTCToken; //Field offset: 0x20
	private IntPtr m_CTCTokenType; //Field offset: 0x28
	private IntPtr m_CatalogRegion; //Field offset: 0x30

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out CheckoutCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

