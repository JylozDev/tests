namespace Epic.OnlineServices.AntiCheatClient;

internal struct UnregisterPeerOptionsInternal : ISettable<UnregisterPeerOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_PeerHandle; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref UnregisterPeerOptions other) { }

}

