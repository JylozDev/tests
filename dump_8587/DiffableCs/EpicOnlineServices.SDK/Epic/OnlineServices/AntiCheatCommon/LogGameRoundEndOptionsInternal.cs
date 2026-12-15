namespace Epic.OnlineServices.AntiCheatCommon;

internal struct LogGameRoundEndOptionsInternal : ISettable<LogGameRoundEndOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_WinningTeamId; //Field offset: 0x4

	public override void Dispose() { }

	public override void Set(ref LogGameRoundEndOptions other) { }

}

