namespace Epic.OnlineServices.Lobby;

internal struct LobbySearchSetParameterOptionsInternal : ISettable<LobbySearchSetParameterOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Parameter; //Field offset: 0x8
	private ComparisonOp m_ComparisonOp; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref LobbySearchSetParameterOptions other) { }

}

