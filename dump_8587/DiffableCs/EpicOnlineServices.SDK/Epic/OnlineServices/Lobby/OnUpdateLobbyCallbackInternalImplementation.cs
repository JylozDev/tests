namespace Epic.OnlineServices.Lobby;

internal static class OnUpdateLobbyCallbackInternalImplementation
{
	private static OnUpdateLobbyCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnUpdateLobbyCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnUpdateLobbyCallbackInternal))]
	public static void EntryPoint(ref UpdateLobbyCallbackInfoInternal data) { }

	public static OnUpdateLobbyCallbackInternal get_Delegate() { }

}

