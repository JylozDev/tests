namespace Epic.OnlineServices.Leaderboards;

internal struct CopyLeaderboardUserScoreByIndexOptionsInternal : ISettable<CopyLeaderboardUserScoreByIndexOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_LeaderboardUserScoreIndex; //Field offset: 0x4
	private IntPtr m_StatName; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref CopyLeaderboardUserScoreByIndexOptions other) { }

}

