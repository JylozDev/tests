namespace Epic.OnlineServices.Leaderboards;

internal struct CopyLeaderboardUserScoreByUserIdOptionsInternal : ISettable<CopyLeaderboardUserScoreByUserIdOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_UserId; //Field offset: 0x8
	private IntPtr m_StatName; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref CopyLeaderboardUserScoreByUserIdOptions other) { }

}

