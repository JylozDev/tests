namespace Epic.OnlineServices.Achievements;

internal struct CopyUnlockedAchievementByIndexOptionsInternal : ISettable<CopyUnlockedAchievementByIndexOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_UserId; //Field offset: 0x8
	private uint m_AchievementIndex; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref CopyUnlockedAchievementByIndexOptions other) { }

}

