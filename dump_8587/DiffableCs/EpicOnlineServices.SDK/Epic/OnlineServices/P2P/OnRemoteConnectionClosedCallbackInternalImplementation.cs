namespace Epic.OnlineServices.P2P;

internal static class OnRemoteConnectionClosedCallbackInternalImplementation
{
	private static OnRemoteConnectionClosedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnRemoteConnectionClosedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnRemoteConnectionClosedCallbackInternal))]
	public static void EntryPoint(ref OnRemoteConnectionClosedInfoInternal data) { }

	public static OnRemoteConnectionClosedCallbackInternal get_Delegate() { }

}

