namespace Epic.OnlineServices.Leaderboards;

internal struct DefinitionInternal : IGettable<Definition>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LeaderboardId; //Field offset: 0x8
	private IntPtr m_StatName; //Field offset: 0x10
	private LeaderboardAggregation m_Aggregation; //Field offset: 0x18
	private long m_StartTime; //Field offset: 0x20
	private long m_EndTime; //Field offset: 0x28

	public override void Get(out Definition other) { }

}

