namespace Epic.OnlineServices.Achievements;

internal static class OnQueryDefinitionsCompleteCallbackInternalImplementation
{
	private static OnQueryDefinitionsCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryDefinitionsCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryDefinitionsCompleteCallbackInternal))]
	public static void EntryPoint(ref OnQueryDefinitionsCompleteCallbackInfoInternal data) { }

	public static OnQueryDefinitionsCompleteCallbackInternal get_Delegate() { }

}

