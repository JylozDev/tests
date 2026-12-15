namespace Epic.OnlineServices.Leaderboards;

internal struct QueryLeaderboardDefinitionsOptionsInternal : ISettable<QueryLeaderboardDefinitionsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private long m_StartTime; //Field offset: 0x8
	private long m_EndTime; //Field offset: 0x10
	private IntPtr m_LocalUserId; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref QueryLeaderboardDefinitionsOptions other) { }

}

