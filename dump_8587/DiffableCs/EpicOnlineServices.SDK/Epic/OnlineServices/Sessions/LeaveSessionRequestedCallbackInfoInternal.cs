namespace Epic.OnlineServices.Sessions;

internal struct LeaveSessionRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LeaveSessionRequestedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_SessionName; //Field offset: 0x10

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out LeaveSessionRequestedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

