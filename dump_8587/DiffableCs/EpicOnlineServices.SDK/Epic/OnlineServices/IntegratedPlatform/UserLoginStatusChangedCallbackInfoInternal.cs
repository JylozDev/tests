namespace Epic.OnlineServices.IntegratedPlatform;

internal struct UserLoginStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<UserLoginStatusChangedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_PlatformType; //Field offset: 0x8
	private IntPtr m_LocalPlatformUserId; //Field offset: 0x10
	private IntPtr m_AccountId; //Field offset: 0x18
	private IntPtr m_ProductUserId; //Field offset: 0x20
	private LoginStatus m_PreviousLoginStatus; //Field offset: 0x28
	private LoginStatus m_CurrentLoginStatus; //Field offset: 0x2C

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out UserLoginStatusChangedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

