namespace Epic.OnlineServices.Lobby;

internal struct LeaveRTCRoomCallbackInfoInternal : ICallbackInfoInternal, IGettable<LeaveRTCRoomCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_LobbyId; //Field offset: 0x10

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out LeaveRTCRoomCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

