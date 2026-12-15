namespace Epic.OnlineServices.UserInfo;

internal struct BestDisplayNameInternal : IGettable<BestDisplayName>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_UserId; //Field offset: 0x8
	private IntPtr m_DisplayName; //Field offset: 0x10
	private IntPtr m_DisplayNameSanitized; //Field offset: 0x18
	private IntPtr m_Nickname; //Field offset: 0x20
	private uint m_PlatformType; //Field offset: 0x28

	public override void Get(out BestDisplayName other) { }

}

