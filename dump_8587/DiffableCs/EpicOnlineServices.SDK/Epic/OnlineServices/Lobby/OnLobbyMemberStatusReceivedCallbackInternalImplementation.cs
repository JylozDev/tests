namespace Epic.OnlineServices.Lobby;

internal static class OnLobbyMemberStatusReceivedCallbackInternalImplementation
{
	private static OnLobbyMemberStatusReceivedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnLobbyMemberStatusReceivedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnLobbyMemberStatusReceivedCallbackInternal))]
	public static void EntryPoint(ref LobbyMemberStatusReceivedCallbackInfoInternal data) { }

	public static OnLobbyMemberStatusReceivedCallbackInternal get_Delegate() { }

}

