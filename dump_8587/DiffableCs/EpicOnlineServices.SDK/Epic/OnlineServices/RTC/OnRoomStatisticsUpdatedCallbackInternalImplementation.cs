namespace Epic.OnlineServices.RTC;

internal static class OnRoomStatisticsUpdatedCallbackInternalImplementation
{
	private static OnRoomStatisticsUpdatedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnRoomStatisticsUpdatedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnRoomStatisticsUpdatedCallbackInternal))]
	public static void EntryPoint(ref RoomStatisticsUpdatedInfoInternal data) { }

	public static OnRoomStatisticsUpdatedCallbackInternal get_Delegate() { }

}

