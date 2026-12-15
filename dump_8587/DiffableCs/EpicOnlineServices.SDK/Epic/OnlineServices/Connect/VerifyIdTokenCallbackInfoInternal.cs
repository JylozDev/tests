namespace Epic.OnlineServices.Connect;

internal struct VerifyIdTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<VerifyIdTokenCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_ProductUserId; //Field offset: 0x10
	private int m_IsAccountInfoPresent; //Field offset: 0x18
	private ExternalAccountType m_AccountIdType; //Field offset: 0x1C
	private IntPtr m_AccountId; //Field offset: 0x20
	private IntPtr m_Platform; //Field offset: 0x28
	private IntPtr m_DeviceType; //Field offset: 0x30
	private IntPtr m_ClientId; //Field offset: 0x38
	private IntPtr m_ProductId; //Field offset: 0x40
	private IntPtr m_SandboxId; //Field offset: 0x48
	private IntPtr m_DeploymentId; //Field offset: 0x50

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out VerifyIdTokenCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

