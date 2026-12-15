namespace Epic.OnlineServices.Achievements;

internal struct CopyUnlockedAchievementByAchievementIdOptionsInternal : ISettable<CopyUnlockedAchievementByAchievementIdOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_UserId; //Field offset: 0x8
	private IntPtr m_AchievementId; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref CopyUnlockedAchievementByAchievementIdOptions other) { }

}

