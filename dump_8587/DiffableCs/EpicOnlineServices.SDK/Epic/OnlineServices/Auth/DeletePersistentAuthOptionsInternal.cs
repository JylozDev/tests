namespace Epic.OnlineServices.Auth;

internal struct DeletePersistentAuthOptionsInternal : ISettable<DeletePersistentAuthOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_RefreshToken; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref DeletePersistentAuthOptions other) { }

}

