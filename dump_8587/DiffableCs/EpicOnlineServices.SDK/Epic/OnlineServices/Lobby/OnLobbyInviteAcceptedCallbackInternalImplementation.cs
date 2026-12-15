namespace Epic.OnlineServices.Lobby;

internal static class OnLobbyInviteAcceptedCallbackInternalImplementation
{
	private static OnLobbyInviteAcceptedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnLobbyInviteAcceptedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnLobbyInviteAcceptedCallbackInternal))]
	public static void EntryPoint(ref LobbyInviteAcceptedCallbackInfoInternal data) { }

	public static OnLobbyInviteAcceptedCallbackInternal get_Delegate() { }

}

