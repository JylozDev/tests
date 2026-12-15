namespace Epic.OnlineServices.RTCAudio;

internal struct OnUnregisterPlatformUserCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnUnregisterPlatformUserCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_PlatformUserId; //Field offset: 0x10

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out OnUnregisterPlatformUserCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

