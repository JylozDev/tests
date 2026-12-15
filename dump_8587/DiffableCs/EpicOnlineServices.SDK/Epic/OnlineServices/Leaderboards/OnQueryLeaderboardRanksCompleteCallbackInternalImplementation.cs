namespace Epic.OnlineServices.Leaderboards;

internal static class OnQueryLeaderboardRanksCompleteCallbackInternalImplementation
{
	private static OnQueryLeaderboardRanksCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryLeaderboardRanksCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryLeaderboardRanksCompleteCallbackInternal))]
	public static void EntryPoint(ref OnQueryLeaderboardRanksCompleteCallbackInfoInternal data) { }

	public static OnQueryLeaderboardRanksCompleteCallbackInternal get_Delegate() { }

}

