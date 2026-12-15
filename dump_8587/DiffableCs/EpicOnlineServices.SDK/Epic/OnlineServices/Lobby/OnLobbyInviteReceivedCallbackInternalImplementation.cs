namespace Epic.OnlineServices.Lobby;

internal static class OnLobbyInviteReceivedCallbackInternalImplementation
{
	private static OnLobbyInviteReceivedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnLobbyInviteReceivedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnLobbyInviteReceivedCallbackInternal))]
	public static void EntryPoint(ref LobbyInviteReceivedCallbackInfoInternal data) { }

	public static OnLobbyInviteReceivedCallbackInternal get_Delegate() { }

}

