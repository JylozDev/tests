namespace Epic.OnlineServices.Sessions;

internal struct SessionDetailsSettingsInternal : IGettable<SessionDetailsSettings>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_BucketId; //Field offset: 0x8
	private uint m_NumPublicConnections; //Field offset: 0x10
	private int m_AllowJoinInProgress; //Field offset: 0x14
	private OnlineSessionPermissionLevel m_PermissionLevel; //Field offset: 0x18
	private int m_InvitesAllowed; //Field offset: 0x1C
	private int m_SanctionsEnabled; //Field offset: 0x20
	private IntPtr m_AllowedPlatformIds; //Field offset: 0x28
	private uint m_AllowedPlatformIdsCount; //Field offset: 0x30

	public override void Get(out SessionDetailsSettings other) { }

}

