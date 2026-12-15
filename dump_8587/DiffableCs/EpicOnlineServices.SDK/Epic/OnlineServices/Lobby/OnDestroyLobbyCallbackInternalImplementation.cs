namespace Epic.OnlineServices.Lobby;

internal static class OnDestroyLobbyCallbackInternalImplementation
{
	private static OnDestroyLobbyCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnDestroyLobbyCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnDestroyLobbyCallbackInternal))]
	public static void EntryPoint(ref DestroyLobbyCallbackInfoInternal data) { }

	public static OnDestroyLobbyCallbackInternal get_Delegate() { }

}

