namespace Epic.OnlineServices.Lobby;

internal struct LobbyUpdateReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyUpdateReceivedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LobbyId; //Field offset: 0x8

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out LobbyUpdateReceivedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

