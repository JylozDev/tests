namespace Epic.OnlineServices.Lobby;

internal static class LobbySearchOnFindCallbackInternalImplementation
{
	private static LobbySearchOnFindCallbackInternal s_Delegate; //Field offset: 0x0

	public static LobbySearchOnFindCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(LobbySearchOnFindCallbackInternal))]
	public static void EntryPoint(ref LobbySearchFindCallbackInfoInternal data) { }

	public static LobbySearchOnFindCallbackInternal get_Delegate() { }

}

