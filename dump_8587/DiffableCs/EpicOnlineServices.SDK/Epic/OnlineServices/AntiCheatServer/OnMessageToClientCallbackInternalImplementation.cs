namespace Epic.OnlineServices.AntiCheatServer;

internal static class OnMessageToClientCallbackInternalImplementation
{
	private static OnMessageToClientCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnMessageToClientCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnMessageToClientCallbackInternal))]
	public static void EntryPoint(ref OnMessageToClientCallbackInfoInternal data) { }

	public static OnMessageToClientCallbackInternal get_Delegate() { }

}

