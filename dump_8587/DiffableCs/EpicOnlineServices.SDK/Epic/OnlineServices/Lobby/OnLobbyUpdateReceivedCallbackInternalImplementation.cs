namespace Epic.OnlineServices.Lobby;

internal static class OnLobbyUpdateReceivedCallbackInternalImplementation
{
	private static OnLobbyUpdateReceivedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnLobbyUpdateReceivedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnLobbyUpdateReceivedCallbackInternal))]
	public static void EntryPoint(ref LobbyUpdateReceivedCallbackInfoInternal data) { }

	public static OnLobbyUpdateReceivedCallbackInternal get_Delegate() { }

}

