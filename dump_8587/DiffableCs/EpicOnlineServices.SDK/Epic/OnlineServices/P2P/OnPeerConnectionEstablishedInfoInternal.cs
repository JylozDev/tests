namespace Epic.OnlineServices.P2P;

internal struct OnPeerConnectionEstablishedInfoInternal : ICallbackInfoInternal, IGettable<OnPeerConnectionEstablishedInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RemoteUserId; //Field offset: 0x10
	private IntPtr m_SocketId; //Field offset: 0x18
	private ConnectionEstablishedType m_ConnectionType; //Field offset: 0x20
	private NetworkConnectionType m_NetworkType; //Field offset: 0x24

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out OnPeerConnectionEstablishedInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

