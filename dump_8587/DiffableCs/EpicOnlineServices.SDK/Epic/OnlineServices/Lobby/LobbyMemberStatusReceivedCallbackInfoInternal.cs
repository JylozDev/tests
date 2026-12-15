namespace Epic.OnlineServices.Lobby;

internal struct LobbyMemberStatusReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyMemberStatusReceivedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LobbyId; //Field offset: 0x8
	private IntPtr m_TargetUserId; //Field offset: 0x10
	private LobbyMemberStatus m_CurrentStatus; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out LobbyMemberStatusReceivedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

