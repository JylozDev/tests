namespace Epic.OnlineServices.Achievements;

internal static class OnAchievementsUnlockedCallbackInternalImplementation
{
	private static OnAchievementsUnlockedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnAchievementsUnlockedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnAchievementsUnlockedCallbackInternal))]
	public static void EntryPoint(ref OnAchievementsUnlockedCallbackInfoInternal data) { }

	public static OnAchievementsUnlockedCallbackInternal get_Delegate() { }

}

