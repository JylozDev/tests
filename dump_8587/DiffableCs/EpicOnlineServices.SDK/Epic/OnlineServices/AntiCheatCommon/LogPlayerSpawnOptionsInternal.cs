namespace Epic.OnlineServices.AntiCheatCommon;

internal struct LogPlayerSpawnOptionsInternal : ISettable<LogPlayerSpawnOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_SpawnedPlayerHandle; //Field offset: 0x8
	private uint m_TeamId; //Field offset: 0x10
	private uint m_CharacterId; //Field offset: 0x14

	public override void Dispose() { }

	public override void Set(ref LogPlayerSpawnOptions other) { }

}

