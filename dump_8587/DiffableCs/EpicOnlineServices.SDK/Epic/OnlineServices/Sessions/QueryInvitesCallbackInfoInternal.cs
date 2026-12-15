namespace Epic.OnlineServices.Sessions;

internal struct QueryInvitesCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryInvitesCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out QueryInvitesCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

