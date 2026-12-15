namespace Epic.OnlineServices.Lobby;

internal struct LobbySearchSetMaxResultsOptionsInternal : ISettable<LobbySearchSetMaxResultsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_MaxResults; //Field offset: 0x4

	public override void Dispose() { }

	public override void Set(ref LobbySearchSetMaxResultsOptions other) { }

}

