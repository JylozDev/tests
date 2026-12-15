namespace Epic.OnlineServices.RTC;

internal static class OnLeaveRoomCallbackInternalImplementation
{
	private static OnLeaveRoomCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnLeaveRoomCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnLeaveRoomCallbackInternal))]
	public static void EntryPoint(ref LeaveRoomCallbackInfoInternal data) { }

	public static OnLeaveRoomCallbackInternal get_Delegate() { }

}

