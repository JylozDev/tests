namespace Epic.OnlineServices.Lobby;

internal static class OnLeaveLobbyRequestedCallbackInternalImplementation
{
	private static OnLeaveLobbyRequestedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnLeaveLobbyRequestedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnLeaveLobbyRequestedCallbackInternal))]
	public static void EntryPoint(ref LeaveLobbyRequestedCallbackInfoInternal data) { }

	public static OnLeaveLobbyRequestedCallbackInternal get_Delegate() { }

}

