namespace Epic.OnlineServices.Platform;

internal struct InitializeThreadAffinityInternal : ISettable<InitializeThreadAffinity>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private ulong m_NetworkWork; //Field offset: 0x8
	private ulong m_StorageIo; //Field offset: 0x10
	private ulong m_WebSocketIo; //Field offset: 0x18
	private ulong m_P2PIo; //Field offset: 0x20
	private ulong m_HttpRequestIo; //Field offset: 0x28
	private ulong m_RTCIo; //Field offset: 0x30
	private ulong m_EmbeddedOverlayMainThread; //Field offset: 0x38
	private ulong m_EmbeddedOverlayWorkerThreads; //Field offset: 0x40
	private ulong m_CryptographyWork; //Field offset: 0x48

	public override void Dispose() { }

	public override void Set(ref InitializeThreadAffinity other) { }

}

