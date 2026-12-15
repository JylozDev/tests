namespace Epic.OnlineServices.AntiCheatServer;

internal static class OnClientAuthStatusChangedCallbackInternalImplementation
{
	private static OnClientAuthStatusChangedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnClientAuthStatusChangedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnClientAuthStatusChangedCallbackInternal))]
	public static void EntryPoint(ref OnClientAuthStatusChangedCallbackInfoInternal data) { }

	public static OnClientAuthStatusChangedCallbackInternal get_Delegate() { }

}

