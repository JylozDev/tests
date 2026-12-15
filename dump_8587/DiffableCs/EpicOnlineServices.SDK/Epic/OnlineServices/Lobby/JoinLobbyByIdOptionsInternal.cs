namespace Epic.OnlineServices.Lobby;

internal struct JoinLobbyByIdOptionsInternal : ISettable<JoinLobbyByIdOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LobbyId; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private int m_PresenceEnabled; //Field offset: 0x18
	private IntPtr m_LocalRTCOptions; //Field offset: 0x20
	private int m_CrossplayOptOut; //Field offset: 0x28
	private LobbyRTCRoomJoinActionType m_RTCRoomJoinActionType; //Field offset: 0x2C

	public override void Dispose() { }

	public override void Set(ref JoinLobbyByIdOptions other) { }

}

