namespace Epic.OnlineServices.Connect;

internal struct LogoutOptionsInternal : ISettable<LogoutOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref LogoutOptions other) { }

}

