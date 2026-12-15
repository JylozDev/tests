namespace Epic.OnlineServices.Achievements;

internal struct PlayerAchievementInternal : IGettable<PlayerAchievement>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_AchievementId; //Field offset: 0x8
	private double m_Progress; //Field offset: 0x10
	private long m_UnlockTime; //Field offset: 0x18
	private int m_StatInfoCount; //Field offset: 0x20
	private IntPtr m_StatInfo; //Field offset: 0x28
	private IntPtr m_DisplayName; //Field offset: 0x30
	private IntPtr m_Description; //Field offset: 0x38
	private IntPtr m_IconURL; //Field offset: 0x40
	private IntPtr m_FlavorText; //Field offset: 0x48

	public override void Get(out PlayerAchievement other) { }

}

