namespace Epic.OnlineServices.AntiCheatClient;

internal static class OnPeerAuthStatusChangedCallbackInternalImplementation
{
	private static OnPeerAuthStatusChangedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnPeerAuthStatusChangedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnPeerAuthStatusChangedCallbackInternal))]
	public static void EntryPoint(ref OnClientAuthStatusChangedCallbackInfoInternal data) { }

	public static OnPeerAuthStatusChangedCallbackInternal get_Delegate() { }

}

