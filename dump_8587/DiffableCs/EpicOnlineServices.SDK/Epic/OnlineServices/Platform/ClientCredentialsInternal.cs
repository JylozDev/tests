namespace Epic.OnlineServices.Platform;

internal struct ClientCredentialsInternal : ISettable<ClientCredentials>, IDisposable
{
	private IntPtr m_ClientId; //Field offset: 0x0
	private IntPtr m_ClientSecret; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref ClientCredentials other) { }

}

