namespace Epic.OnlineServices.UserInfo;

internal struct ExternalUserInfoInternal : IGettable<ExternalUserInfo>
{
	private int m_ApiVersion; //Field offset: 0x0
	private ExternalAccountType m_AccountType; //Field offset: 0x4
	private IntPtr m_AccountId; //Field offset: 0x8
	private IntPtr m_DisplayName; //Field offset: 0x10
	private IntPtr m_DisplayNameSanitized; //Field offset: 0x18

	public override void Get(out ExternalUserInfo other) { }

}

