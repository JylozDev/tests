namespace Epic.OnlineServices.Sessions;

internal struct SessionModificationSetMaxPlayersOptionsInternal : ISettable<SessionModificationSetMaxPlayersOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_MaxPlayers; //Field offset: 0x4

	public override void Dispose() { }

	public override void Set(ref SessionModificationSetMaxPlayersOptions other) { }

}

