namespace Epic.OnlineServices.Lobby;

internal static class OnSendLobbyNativeInviteRequestedCallbackInternalImplementation
{
	private static OnSendLobbyNativeInviteRequestedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnSendLobbyNativeInviteRequestedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnSendLobbyNativeInviteRequestedCallbackInternal))]
	public static void EntryPoint(ref SendLobbyNativeInviteRequestedCallbackInfoInternal data) { }

	public static OnSendLobbyNativeInviteRequestedCallbackInternal get_Delegate() { }

}

