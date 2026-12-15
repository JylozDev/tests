namespace Epic.OnlineServices.P2P;

internal struct OnRemoteConnectionClosedInfoInternal : ICallbackInfoInternal, IGettable<OnRemoteConnectionClosedInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RemoteUserId; //Field offset: 0x10
	private IntPtr m_SocketId; //Field offset: 0x18
	private ConnectionClosedReason m_Reason; //Field offset: 0x20

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out OnRemoteConnectionClosedInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

