namespace Epic.OnlineServices.Lobby;

internal struct UpdateLobbyOptionsInternal : ISettable<UpdateLobbyOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LobbyModificationHandle; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref UpdateLobbyOptions other) { }

}

