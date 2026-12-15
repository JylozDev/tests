namespace Epic.OnlineServices.Lobby;

internal struct LobbyModificationAddMemberAttributeOptionsInternal : ISettable<LobbyModificationAddMemberAttributeOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Attribute; //Field offset: 0x8
	private LobbyAttributeVisibility m_Visibility; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref LobbyModificationAddMemberAttributeOptions other) { }

}

