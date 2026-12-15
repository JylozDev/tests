namespace Epic.OnlineServices.RTCAudio;

internal struct OnRegisterPlatformUserCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnRegisterPlatformUserCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_PlatformUserId; //Field offset: 0x10

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out OnRegisterPlatformUserCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

