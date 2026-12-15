namespace Epic.OnlineServices.Leaderboards;

internal static class OnQueryLeaderboardDefinitionsCompleteCallbackInternalImplementation
{
	private static OnQueryLeaderboardDefinitionsCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryLeaderboardDefinitionsCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryLeaderboardDefinitionsCompleteCallbackInternal))]
	public static void EntryPoint(ref OnQueryLeaderboardDefinitionsCompleteCallbackInfoInternal data) { }

	public static OnQueryLeaderboardDefinitionsCompleteCallbackInternal get_Delegate() { }

}

