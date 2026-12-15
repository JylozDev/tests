namespace Epic.OnlineServices.RTCAdmin;

internal static class OnQueryJoinRoomTokenCompleteCallbackInternalImplementation
{
	private static OnQueryJoinRoomTokenCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryJoinRoomTokenCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryJoinRoomTokenCompleteCallbackInternal))]
	public static void EntryPoint(ref QueryJoinRoomTokenCompleteCallbackInfoInternal data) { }

	public static OnQueryJoinRoomTokenCompleteCallbackInternal get_Delegate() { }

}

