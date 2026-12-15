namespace Epic.OnlineServices.Presence;

internal static class OnJoinGameAcceptedCallbackInternalImplementation
{
	private static OnJoinGameAcceptedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnJoinGameAcceptedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnJoinGameAcceptedCallbackInternal))]
	public static void EntryPoint(ref JoinGameAcceptedCallbackInfoInternal data) { }

	public static OnJoinGameAcceptedCallbackInternal get_Delegate() { }

}

