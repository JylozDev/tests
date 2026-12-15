namespace Epic.OnlineServices.Lobby;

internal static class OnLeaveLobbyCallbackInternalImplementation
{
	private static OnLeaveLobbyCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnLeaveLobbyCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnLeaveLobbyCallbackInternal))]
	public static void EntryPoint(ref LeaveLobbyCallbackInfoInternal data) { }

	public static OnLeaveLobbyCallbackInternal get_Delegate() { }

}

