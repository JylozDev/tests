namespace Epic.OnlineServices.Lobby;

internal struct RTCRoomConnectionChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<RTCRoomConnectionChangedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LobbyId; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private int m_IsConnected; //Field offset: 0x18
	private Result m_DisconnectReason; //Field offset: 0x1C

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out RTCRoomConnectionChangedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

