namespace Epic.OnlineServices.RTC;

internal static class OnJoinRoomCallbackInternalImplementation
{
	private static OnJoinRoomCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnJoinRoomCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnJoinRoomCallbackInternal))]
	public static void EntryPoint(ref JoinRoomCallbackInfoInternal data) { }

	public static OnJoinRoomCallbackInternal get_Delegate() { }

}

