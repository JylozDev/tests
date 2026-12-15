namespace Epic.OnlineServices.Leaderboards;

internal struct LeaderboardRecordInternal : IGettable<LeaderboardRecord>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_UserId; //Field offset: 0x8
	private uint m_Rank; //Field offset: 0x10
	private int m_Score; //Field offset: 0x14
	private IntPtr m_UserDisplayName; //Field offset: 0x18

	public override void Get(out LeaderboardRecord other) { }

}

