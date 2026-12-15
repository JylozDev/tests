namespace Epic.OnlineServices.AntiCheatClient;

internal static class OnMessageToServerCallbackInternalImplementation
{
	private static OnMessageToServerCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnMessageToServerCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnMessageToServerCallbackInternal))]
	public static void EntryPoint(ref OnMessageToServerCallbackInfoInternal data) { }

	public static OnMessageToServerCallbackInternal get_Delegate() { }

}

