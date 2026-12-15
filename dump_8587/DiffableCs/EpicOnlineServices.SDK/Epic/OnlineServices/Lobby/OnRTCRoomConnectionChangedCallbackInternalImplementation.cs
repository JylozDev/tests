namespace Epic.OnlineServices.Lobby;

internal static class OnRTCRoomConnectionChangedCallbackInternalImplementation
{
	private static OnRTCRoomConnectionChangedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnRTCRoomConnectionChangedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnRTCRoomConnectionChangedCallbackInternal))]
	public static void EntryPoint(ref RTCRoomConnectionChangedCallbackInfoInternal data) { }

	public static OnRTCRoomConnectionChangedCallbackInternal get_Delegate() { }

}

