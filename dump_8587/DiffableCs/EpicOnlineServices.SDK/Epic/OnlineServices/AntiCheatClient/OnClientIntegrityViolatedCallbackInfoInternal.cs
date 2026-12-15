namespace Epic.OnlineServices.AntiCheatClient;

internal struct OnClientIntegrityViolatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnClientIntegrityViolatedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private AntiCheatClientViolationType m_ViolationType; //Field offset: 0x8
	private IntPtr m_ViolationMessage; //Field offset: 0x10

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out OnClientIntegrityViolatedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

