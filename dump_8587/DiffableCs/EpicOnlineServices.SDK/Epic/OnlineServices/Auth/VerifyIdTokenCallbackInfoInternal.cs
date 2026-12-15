namespace Epic.OnlineServices.Auth;

internal struct VerifyIdTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<VerifyIdTokenCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_ApplicationId; //Field offset: 0x10
	private IntPtr m_ClientId; //Field offset: 0x18
	private IntPtr m_ProductId; //Field offset: 0x20
	private IntPtr m_SandboxId; //Field offset: 0x28
	private IntPtr m_DeploymentId; //Field offset: 0x30
	private IntPtr m_DisplayName; //Field offset: 0x38
	private int m_IsExternalAccountInfoPresent; //Field offset: 0x40
	private ExternalAccountType m_ExternalAccountIdType; //Field offset: 0x44
	private IntPtr m_ExternalAccountId; //Field offset: 0x48
	private IntPtr m_ExternalAccountDisplayName; //Field offset: 0x50
	private IntPtr m_Platform; //Field offset: 0x58

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out VerifyIdTokenCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

