namespace Epic.OnlineServices.Achievements;

internal static class OnQueryPlayerAchievementsCompleteCallbackInternalImplementation
{
	private static OnQueryPlayerAchievementsCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryPlayerAchievementsCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryPlayerAchievementsCompleteCallbackInternal))]
	public static void EntryPoint(ref OnQueryPlayerAchievementsCompleteCallbackInfoInternal data) { }

	public static OnQueryPlayerAchievementsCompleteCallbackInternal get_Delegate() { }

}

