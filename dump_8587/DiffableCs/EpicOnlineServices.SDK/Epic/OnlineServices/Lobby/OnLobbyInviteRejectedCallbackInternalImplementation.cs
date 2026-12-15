namespace Epic.OnlineServices.Lobby;

internal static class OnLobbyInviteRejectedCallbackInternalImplementation
{
	private static OnLobbyInviteRejectedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnLobbyInviteRejectedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnLobbyInviteRejectedCallbackInternal))]
	public static void EntryPoint(ref LobbyInviteRejectedCallbackInfoInternal data) { }

	public static OnLobbyInviteRejectedCallbackInternal get_Delegate() { }

}

