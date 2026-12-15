namespace Epic.OnlineServices.Lobby;

internal struct LobbyDetailsInfoInternal : IGettable<LobbyDetailsInfo>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LobbyId; //Field offset: 0x8
	private IntPtr m_LobbyOwnerUserId; //Field offset: 0x10
	private LobbyPermissionLevel m_PermissionLevel; //Field offset: 0x18
	private uint m_AvailableSlots; //Field offset: 0x1C
	private uint m_MaxMembers; //Field offset: 0x20
	private int m_AllowInvites; //Field offset: 0x24
	private IntPtr m_BucketId; //Field offset: 0x28
	private int m_AllowHostMigration; //Field offset: 0x30
	private int m_RTCRoomEnabled; //Field offset: 0x34
	private int m_AllowJoinById; //Field offset: 0x38
	private int m_RejoinAfterKickRequiresInvite; //Field offset: 0x3C
	private int m_PresenceEnabled; //Field offset: 0x40
	private IntPtr m_AllowedPlatformIds; //Field offset: 0x48
	private uint m_AllowedPlatformIdsCount; //Field offset: 0x50

	public override void Get(out LobbyDetailsInfo other) { }

}

