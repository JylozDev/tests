namespace Epic.OnlineServices.Connect;

internal struct UserLoginInfoInternal : ISettable<UserLoginInfo>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_DisplayName; //Field offset: 0x8
	private IntPtr m_NsaIdToken; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref UserLoginInfo other) { }

}

