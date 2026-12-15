namespace Epic.OnlineServices.AntiCheatClient;

internal static class OnMessageToPeerCallbackInternalImplementation
{
	private static OnMessageToPeerCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnMessageToPeerCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnMessageToPeerCallbackInternal))]
	public static void EntryPoint(ref OnMessageToClientCallbackInfoInternal data) { }

	public static OnMessageToPeerCallbackInternal get_Delegate() { }

}

