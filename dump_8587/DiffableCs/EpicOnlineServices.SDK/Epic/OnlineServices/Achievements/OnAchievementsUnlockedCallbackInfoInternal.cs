namespace Epic.OnlineServices.Achievements;

internal struct OnAchievementsUnlockedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnAchievementsUnlockedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_UserId; //Field offset: 0x8
	private uint m_AchievementsCount; //Field offset: 0x10
	private IntPtr m_AchievementIds; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out OnAchievementsUnlockedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

