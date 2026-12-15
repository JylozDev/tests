namespace Epic.OnlineServices.RTC;

internal static class OnRoomBeforeJoinCallbackInternalImplementation
{
	private static OnRoomBeforeJoinCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnRoomBeforeJoinCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnRoomBeforeJoinCallbackInternal))]
	public static void EntryPoint(ref RoomBeforeJoinCallbackInfoInternal data) { }

	public static OnRoomBeforeJoinCallbackInternal get_Delegate() { }

}

