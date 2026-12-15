namespace Epic.OnlineServices.Achievements;

internal static class OnUnlockAchievementsCompleteCallbackInternalImplementation
{
	private static OnUnlockAchievementsCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnUnlockAchievementsCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnUnlockAchievementsCompleteCallbackInternal))]
	public static void EntryPoint(ref OnUnlockAchievementsCompleteCallbackInfoInternal data) { }

	public static OnUnlockAchievementsCompleteCallbackInternal get_Delegate() { }

}

