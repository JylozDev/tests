namespace Epic.OnlineServices.AntiCheatServer;

internal static class OnClientActionRequiredCallbackInternalImplementation
{
	private static OnClientActionRequiredCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnClientActionRequiredCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnClientActionRequiredCallbackInternal))]
	public static void EntryPoint(ref OnClientActionRequiredCallbackInfoInternal data) { }

	public static OnClientActionRequiredCallbackInternal get_Delegate() { }

}

