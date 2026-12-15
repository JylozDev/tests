namespace Epic.OnlineServices.Lobby;

internal static class OnCreateLobbyCallbackInternalImplementation
{
	private static OnCreateLobbyCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnCreateLobbyCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnCreateLobbyCallbackInternal))]
	public static void EntryPoint(ref CreateLobbyCallbackInfoInternal data) { }

	public static OnCreateLobbyCallbackInternal get_Delegate() { }

}

