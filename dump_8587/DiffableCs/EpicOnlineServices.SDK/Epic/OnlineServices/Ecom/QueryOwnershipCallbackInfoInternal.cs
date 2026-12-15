namespace Epic.OnlineServices.Ecom;

internal struct QueryOwnershipCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryOwnershipCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_ItemOwnership; //Field offset: 0x18
	private uint m_ItemOwnershipCount; //Field offset: 0x20

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out QueryOwnershipCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

