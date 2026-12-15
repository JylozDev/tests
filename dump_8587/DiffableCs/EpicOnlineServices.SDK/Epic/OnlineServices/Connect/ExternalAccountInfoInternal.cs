namespace Epic.OnlineServices.Connect;

internal struct ExternalAccountInfoInternal : IGettable<ExternalAccountInfo>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_ProductUserId; //Field offset: 0x8
	private IntPtr m_DisplayName; //Field offset: 0x10
	private IntPtr m_AccountId; //Field offset: 0x18
	private ExternalAccountType m_AccountIdType; //Field offset: 0x20
	private long m_LastLoginTime; //Field offset: 0x28

	public override void Get(out ExternalAccountInfo other) { }

}

