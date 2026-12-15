namespace Epic.OnlineServices.Lobby;

internal static class OnJoinRTCRoomCallbackInternalImplementation
{
	private static OnJoinRTCRoomCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnJoinRTCRoomCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnJoinRTCRoomCallbackInternal))]
	public static void EntryPoint(ref JoinRTCRoomCallbackInfoInternal data) { }

	public static OnJoinRTCRoomCallbackInternal get_Delegate() { }

}

