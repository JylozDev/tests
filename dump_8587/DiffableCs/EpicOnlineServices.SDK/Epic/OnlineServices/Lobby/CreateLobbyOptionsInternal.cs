namespace Epic.OnlineServices.Lobby;

internal struct CreateLobbyOptionsInternal : ISettable<CreateLobbyOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private uint m_MaxLobbyMembers; //Field offset: 0x10
	private LobbyPermissionLevel m_PermissionLevel; //Field offset: 0x14
	private int m_PresenceEnabled; //Field offset: 0x18
	private int m_AllowInvites; //Field offset: 0x1C
	private IntPtr m_BucketId; //Field offset: 0x20
	private int m_DisableHostMigration; //Field offset: 0x28
	private int m_EnableRTCRoom; //Field offset: 0x2C
	private IntPtr m_LocalRTCOptions; //Field offset: 0x30
	private IntPtr m_LobbyId; //Field offset: 0x38
	private int m_EnableJoinById; //Field offset: 0x40
	private int m_RejoinAfterKickRequiresInvite; //Field offset: 0x44
	private IntPtr m_AllowedPlatformIds; //Field offset: 0x48
	private uint m_AllowedPlatformIdsCount; //Field offset: 0x50
	private int m_CrossplayOptOut; //Field offset: 0x54
	private LobbyRTCRoomJoinActionType m_RTCRoomJoinActionType; //Field offset: 0x58

	public override void Dispose() { }

	public override void Set(ref CreateLobbyOptions other) { }

}

