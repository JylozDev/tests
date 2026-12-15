namespace Epic.OnlineServices.P2P;

internal static class OnIncomingConnectionRequestCallbackInternalImplementation
{
	private static OnIncomingConnectionRequestCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnIncomingConnectionRequestCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnIncomingConnectionRequestCallbackInternal))]
	public static void EntryPoint(ref OnIncomingConnectionRequestInfoInternal data) { }

	public static OnIncomingConnectionRequestCallbackInternal get_Delegate() { }

}

