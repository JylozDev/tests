namespace Epic.OnlineServices.P2P;

internal struct SocketIdInternal : IGettable<SocketId>, ISettable<SocketId>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private Byte[] m_SocketName; //Field offset: 0x8

	public override void Dispose() { }

	public override void Get(out SocketId other) { }

	public override void Set(ref SocketId other) { }

}

