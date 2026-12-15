namespace Epic.OnlineServices.Connect;

internal struct LoginStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LoginStatusChangedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private LoginStatus m_PreviousStatus; //Field offset: 0x10
	private LoginStatus m_CurrentStatus; //Field offset: 0x14

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out LoginStatusChangedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

