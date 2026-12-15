namespace Epic.OnlineServices.P2P;

internal static class OnPeerConnectionInterruptedCallbackInternalImplementation
{
	private static OnPeerConnectionInterruptedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnPeerConnectionInterruptedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnPeerConnectionInterruptedCallbackInternal))]
	public static void EntryPoint(ref OnPeerConnectionInterruptedInfoInternal data) { }

	public static OnPeerConnectionInterruptedCallbackInternal get_Delegate() { }

}

