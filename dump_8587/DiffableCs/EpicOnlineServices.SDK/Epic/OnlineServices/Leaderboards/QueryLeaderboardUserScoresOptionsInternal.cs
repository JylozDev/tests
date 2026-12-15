namespace Epic.OnlineServices.Leaderboards;

internal struct QueryLeaderboardUserScoresOptionsInternal : ISettable<QueryLeaderboardUserScoresOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_UserIds; //Field offset: 0x8
	private uint m_UserIdsCount; //Field offset: 0x10
	private IntPtr m_StatInfo; //Field offset: 0x18
	private uint m_StatInfoCount; //Field offset: 0x20
	private long m_StartTime; //Field offset: 0x28
	private long m_EndTime; //Field offset: 0x30
	private IntPtr m_LocalUserId; //Field offset: 0x38

	public override void Dispose() { }

	public override void Set(ref QueryLeaderboardUserScoresOptions other) { }

}

