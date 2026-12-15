namespace Epic.OnlineServices.Leaderboards;

internal struct CopyLeaderboardRecordByIndexOptionsInternal : ISettable<CopyLeaderboardRecordByIndexOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_LeaderboardRecordIndex; //Field offset: 0x4

	public override void Dispose() { }

	public override void Set(ref CopyLeaderboardRecordByIndexOptions other) { }

}

