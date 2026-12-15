namespace Epic.OnlineServices.Lobby;

internal static class OnJoinLobbyByIdCallbackInternalImplementation
{
	private static OnJoinLobbyByIdCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnJoinLobbyByIdCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnJoinLobbyByIdCallbackInternal))]
	public static void EntryPoint(ref JoinLobbyByIdCallbackInfoInternal data) { }

	public static OnJoinLobbyByIdCallbackInternal get_Delegate() { }

}

