namespace Epic.OnlineServices.Achievements;

internal struct OnAchievementsUnlockedCallbackV2InfoInternal : ICallbackInfoInternal, IGettable<OnAchievementsUnlockedCallbackV2Info>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_UserId; //Field offset: 0x8
	private IntPtr m_AchievementId; //Field offset: 0x10
	private long m_UnlockTime; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out OnAchievementsUnlockedCallbackV2Info other) { }

	public override IntPtr get_ClientDataPointer() { }

}

