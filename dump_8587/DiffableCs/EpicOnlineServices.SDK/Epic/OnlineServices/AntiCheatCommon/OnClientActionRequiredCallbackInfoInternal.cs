namespace Epic.OnlineServices.AntiCheatCommon;

internal struct OnClientActionRequiredCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnClientActionRequiredCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_ClientHandle; //Field offset: 0x8
	private AntiCheatCommonClientAction m_ClientAction; //Field offset: 0x10
	private AntiCheatCommonClientActionReason m_ActionReasonCode; //Field offset: 0x14
	private IntPtr m_ActionReasonDetailsString; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out OnClientActionRequiredCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

