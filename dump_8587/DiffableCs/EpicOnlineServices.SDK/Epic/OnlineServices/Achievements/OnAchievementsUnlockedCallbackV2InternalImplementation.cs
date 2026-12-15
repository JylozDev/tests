namespace Epic.OnlineServices.Achievements;

internal static class OnAchievementsUnlockedCallbackV2InternalImplementation
{
	private static OnAchievementsUnlockedCallbackV2Internal s_Delegate; //Field offset: 0x0

	public static OnAchievementsUnlockedCallbackV2Internal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnAchievementsUnlockedCallbackV2Internal))]
	public static void EntryPoint(ref OnAchievementsUnlockedCallbackV2InfoInternal data) { }

	public static OnAchievementsUnlockedCallbackV2Internal get_Delegate() { }

}

