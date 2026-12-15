namespace Epic.OnlineServices.Achievements;

internal struct UnlockAchievementsOptionsInternal : ISettable<UnlockAchievementsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_UserId; //Field offset: 0x8
	private IntPtr m_AchievementIds; //Field offset: 0x10
	private uint m_AchievementsCount; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref UnlockAchievementsOptions other) { }

}

