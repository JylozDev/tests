namespace Epic.OnlineServices.Achievements;

internal struct UnlockedAchievementInternal : IGettable<UnlockedAchievement>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_AchievementId; //Field offset: 0x8
	private long m_UnlockTime; //Field offset: 0x10

	public override void Get(out UnlockedAchievement other) { }

}

