namespace Epic.OnlineServices.AntiCheatCommon;

internal struct SetGameSessionIdOptionsInternal : ISettable<SetGameSessionIdOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_GameSessionId; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref SetGameSessionIdOptions other) { }

}

