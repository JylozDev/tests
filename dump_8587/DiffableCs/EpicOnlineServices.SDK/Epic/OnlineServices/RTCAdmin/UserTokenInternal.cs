namespace Epic.OnlineServices.RTCAdmin;

internal struct UserTokenInternal : IGettable<UserToken>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_ProductUserId; //Field offset: 0x8
	private IntPtr m_Token; //Field offset: 0x10

	public override void Get(out UserToken other) { }

}

