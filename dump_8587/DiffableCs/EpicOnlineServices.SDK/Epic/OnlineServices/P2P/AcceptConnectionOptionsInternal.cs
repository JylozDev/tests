namespace Epic.OnlineServices.P2P;

internal struct AcceptConnectionOptionsInternal : ISettable<AcceptConnectionOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RemoteUserId; //Field offset: 0x10
	private IntPtr m_SocketId; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref AcceptConnectionOptions other) { }

}

