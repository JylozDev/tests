namespace Epic.OnlineServices.Lobby;

internal static class OnJoinLobbyAcceptedCallbackInternalImplementation
{
	private static OnJoinLobbyAcceptedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnJoinLobbyAcceptedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnJoinLobbyAcceptedCallbackInternal))]
	public static void EntryPoint(ref JoinLobbyAcceptedCallbackInfoInternal data) { }

	public static OnJoinLobbyAcceptedCallbackInternal get_Delegate() { }

}

