namespace Epic.OnlineServices.Lobby;

internal struct LobbyModificationSetMaxMembersOptionsInternal : ISettable<LobbyModificationSetMaxMembersOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_MaxMembers; //Field offset: 0x4

	public override void Dispose() { }

	public override void Set(ref LobbyModificationSetMaxMembersOptions other) { }

}

