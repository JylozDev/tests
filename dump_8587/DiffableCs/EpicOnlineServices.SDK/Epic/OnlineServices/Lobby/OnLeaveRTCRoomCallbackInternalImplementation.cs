namespace Epic.OnlineServices.Lobby;

internal static class OnLeaveRTCRoomCallbackInternalImplementation
{
	private static OnLeaveRTCRoomCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnLeaveRTCRoomCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnLeaveRTCRoomCallbackInternal))]
	public static void EntryPoint(ref LeaveRTCRoomCallbackInfoInternal data) { }

	public static OnLeaveRTCRoomCallbackInternal get_Delegate() { }

}

