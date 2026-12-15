namespace Epic.OnlineServices.UserInfo;

internal struct UserInfoDataInternal : IGettable<UserInfoData>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_UserId; //Field offset: 0x8
	private IntPtr m_Country; //Field offset: 0x10
	private IntPtr m_DisplayName; //Field offset: 0x18
	private IntPtr m_PreferredLanguage; //Field offset: 0x20
	private IntPtr m_Nickname; //Field offset: 0x28
	private IntPtr m_DisplayNameSanitized; //Field offset: 0x30

	public override void Get(out UserInfoData other) { }

}

