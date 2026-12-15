namespace Epic.OnlineServices.KWS;

internal struct CreateUserCallbackInfoInternal : ICallbackInfoInternal, IGettable<CreateUserCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_KWSUserId; //Field offset: 0x18
	private int m_IsMinor; //Field offset: 0x20

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out CreateUserCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

