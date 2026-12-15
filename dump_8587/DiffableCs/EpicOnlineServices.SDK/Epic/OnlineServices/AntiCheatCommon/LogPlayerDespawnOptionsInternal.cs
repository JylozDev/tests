namespace Epic.OnlineServices.AntiCheatCommon;

internal struct LogPlayerDespawnOptionsInternal : ISettable<LogPlayerDespawnOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_DespawnedPlayerHandle; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref LogPlayerDespawnOptions other) { }

}

