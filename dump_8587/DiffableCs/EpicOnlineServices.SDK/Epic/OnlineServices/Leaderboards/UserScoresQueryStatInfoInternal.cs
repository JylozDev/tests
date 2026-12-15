namespace Epic.OnlineServices.Leaderboards;

internal struct UserScoresQueryStatInfoInternal : ISettable<UserScoresQueryStatInfo>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_StatName; //Field offset: 0x8
	private LeaderboardAggregation m_Aggregation; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref UserScoresQueryStatInfo other) { }

}

