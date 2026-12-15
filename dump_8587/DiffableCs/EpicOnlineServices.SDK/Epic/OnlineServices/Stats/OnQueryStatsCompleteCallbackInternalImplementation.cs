namespace Epic.OnlineServices.Stats;

internal static class OnQueryStatsCompleteCallbackInternalImplementation
{
	private static OnQueryStatsCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryStatsCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryStatsCompleteCallbackInternal))]
	public static void EntryPoint(ref OnQueryStatsCompleteCallbackInfoInternal data) { }

	public static OnQueryStatsCompleteCallbackInternal get_Delegate() { }

}

