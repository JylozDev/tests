namespace Epic.OnlineServices.Leaderboards;

internal struct LeaderboardUserScoreInternal : IGettable<LeaderboardUserScore>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_UserId; //Field offset: 0x8
	private int m_Score; //Field offset: 0x10

	public override void Get(out LeaderboardUserScore other) { }

}

