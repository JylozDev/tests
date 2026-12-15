namespace Epic.OnlineServices.Auth;

internal struct VerifyUserAuthOptionsInternal : ISettable<VerifyUserAuthOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_AuthToken; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref VerifyUserAuthOptions other) { }

}

