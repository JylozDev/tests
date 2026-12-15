namespace Epic.OnlineServices.Sessions;

internal struct SessionInviteRejectedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SessionInviteRejectedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_InviteId; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_TargetUserId; //Field offset: 0x18
	private IntPtr m_SessionId; //Field offset: 0x20

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out SessionInviteRejectedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

