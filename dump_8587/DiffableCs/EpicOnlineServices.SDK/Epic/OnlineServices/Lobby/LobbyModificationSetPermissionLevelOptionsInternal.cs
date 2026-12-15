namespace Epic.OnlineServices.Lobby;

internal struct LobbyModificationSetPermissionLevelOptionsInternal : ISettable<LobbyModificationSetPermissionLevelOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private LobbyPermissionLevel m_PermissionLevel; //Field offset: 0x4

	public override void Dispose() { }

	public override void Set(ref LobbyModificationSetPermissionLevelOptions other) { }

}

