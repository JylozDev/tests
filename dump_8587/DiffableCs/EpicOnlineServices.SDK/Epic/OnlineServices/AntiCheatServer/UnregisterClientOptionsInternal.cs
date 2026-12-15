namespace Epic.OnlineServices.AntiCheatServer;

internal struct UnregisterClientOptionsInternal : ISettable<UnregisterClientOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_ClientHandle; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref UnregisterClientOptions other) { }

}

