namespace Epic.OnlineServices.Connect;

internal struct LoginOptionsInternal : ISettable<LoginOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Credentials; //Field offset: 0x8
	private IntPtr m_UserLoginInfo; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref LoginOptions other) { }

}

