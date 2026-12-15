namespace Epic.OnlineServices.Sessions;

internal struct SessionModificationSetHostAddressOptionsInternal : ISettable<SessionModificationSetHostAddressOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_HostAddress; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref SessionModificationSetHostAddressOptions other) { }

}

