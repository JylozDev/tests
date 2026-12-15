namespace Epic.OnlineServices.Leaderboards;

internal struct QueryLeaderboardRanksOptionsInternal : ISettable<QueryLeaderboardRanksOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LeaderboardId; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref QueryLeaderboardRanksOptions other) { }

}

