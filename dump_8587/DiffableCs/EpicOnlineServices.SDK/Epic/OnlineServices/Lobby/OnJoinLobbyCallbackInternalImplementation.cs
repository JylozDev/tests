namespace Epic.OnlineServices.Lobby;

internal static class OnJoinLobbyCallbackInternalImplementation
{
	private static OnJoinLobbyCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnJoinLobbyCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnJoinLobbyCallbackInternal))]
	public static void EntryPoint(ref JoinLobbyCallbackInfoInternal data) { }

	public static OnJoinLobbyCallbackInternal get_Delegate() { }

}

