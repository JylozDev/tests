namespace Epic.OnlineServices.AntiCheatClient;

internal static class OnPeerActionRequiredCallbackInternalImplementation
{
	private static OnPeerActionRequiredCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnPeerActionRequiredCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnPeerActionRequiredCallbackInternal))]
	public static void EntryPoint(ref OnClientActionRequiredCallbackInfoInternal data) { }

	public static OnPeerActionRequiredCallbackInternal get_Delegate() { }

}

