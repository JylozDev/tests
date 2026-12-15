namespace Epic.OnlineServices.Achievements;

internal struct OnUnlockAchievementsCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnUnlockAchievementsCompleteCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_UserId; //Field offset: 0x10
	private uint m_AchievementsCount; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out OnUnlockAchievementsCompleteCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

