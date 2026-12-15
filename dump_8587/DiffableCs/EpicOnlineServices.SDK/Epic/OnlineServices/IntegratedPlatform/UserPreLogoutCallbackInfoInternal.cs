namespace Epic.OnlineServices.IntegratedPlatform;

internal struct UserPreLogoutCallbackInfoInternal : ICallbackInfoInternal, IGettable<UserPreLogoutCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_PlatformType; //Field offset: 0x8
	private IntPtr m_LocalPlatformUserId; //Field offset: 0x10
	private IntPtr m_AccountId; //Field offset: 0x18
	private IntPtr m_ProductUserId; //Field offset: 0x20

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out UserPreLogoutCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

