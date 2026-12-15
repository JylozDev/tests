namespace Epic.OnlineServices.P2P;

internal static class OnPeerConnectionEstablishedCallbackInternalImplementation
{
	private static OnPeerConnectionEstablishedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnPeerConnectionEstablishedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnPeerConnectionEstablishedCallbackInternal))]
	public static void EntryPoint(ref OnPeerConnectionEstablishedInfoInternal data) { }

	public static OnPeerConnectionEstablishedCallbackInternal get_Delegate() { }

}

