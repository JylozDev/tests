namespace Epic.OnlineServices.UserInfo;

internal struct QueryUserInfoByExternalAccountCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryUserInfoByExternalAccountCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_ExternalAccountId; //Field offset: 0x18
	private ExternalAccountType m_AccountType; //Field offset: 0x20
	private IntPtr m_TargetUserId; //Field offset: 0x28

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out QueryUserInfoByExternalAccountCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

