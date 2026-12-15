namespace Epic.OnlineServices.Lobby;

internal static class OnLobbyMemberUpdateReceivedCallbackInternalImplementation
{
	private static OnLobbyMemberUpdateReceivedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnLobbyMemberUpdateReceivedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnLobbyMemberUpdateReceivedCallbackInternal))]
	public static void EntryPoint(ref LobbyMemberUpdateReceivedCallbackInfoInternal data) { }

	public static OnLobbyMemberUpdateReceivedCallbackInternal get_Delegate() { }

}

