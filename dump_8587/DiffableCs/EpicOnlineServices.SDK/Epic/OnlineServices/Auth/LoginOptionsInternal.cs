namespace Epic.OnlineServices.Auth;

internal struct LoginOptionsInternal : ISettable<LoginOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Credentials; //Field offset: 0x8
	private AuthScopeFlags m_ScopeFlags; //Field offset: 0x10
	private LoginFlags m_LoginFlags; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref LoginOptions other) { }

}

