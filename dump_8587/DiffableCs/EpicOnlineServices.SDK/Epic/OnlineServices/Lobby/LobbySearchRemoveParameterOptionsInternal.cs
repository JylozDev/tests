namespace Epic.OnlineServices.Lobby;

internal struct LobbySearchRemoveParameterOptionsInternal : ISettable<LobbySearchRemoveParameterOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Key; //Field offset: 0x8
	private ComparisonOp m_ComparisonOp; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref LobbySearchRemoveParameterOptions other) { }

}

