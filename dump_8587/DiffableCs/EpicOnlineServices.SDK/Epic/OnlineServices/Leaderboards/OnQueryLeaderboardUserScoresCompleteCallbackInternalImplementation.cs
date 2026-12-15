namespace Epic.OnlineServices.Leaderboards;

internal static class OnQueryLeaderboardUserScoresCompleteCallbackInternalImplementation
{
	private static OnQueryLeaderboardUserScoresCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryLeaderboardUserScoresCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryLeaderboardUserScoresCompleteCallbackInternal))]
	public static void EntryPoint(ref OnQueryLeaderboardUserScoresCompleteCallbackInfoInternal data) { }

	public static OnQueryLeaderboardUserScoresCompleteCallbackInternal get_Delegate() { }

}

