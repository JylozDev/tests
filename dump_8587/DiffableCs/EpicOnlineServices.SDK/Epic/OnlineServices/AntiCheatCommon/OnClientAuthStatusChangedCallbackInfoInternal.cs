namespace Epic.OnlineServices.AntiCheatCommon;

internal struct OnClientAuthStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnClientAuthStatusChangedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_ClientHandle; //Field offset: 0x8
	private AntiCheatCommonClientAuthStatus m_ClientAuthStatus; //Field offset: 0x10

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out OnClientAuthStatusChangedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

