namespace Epic.OnlineServices.RTCData;

internal static class OnDataReceivedCallbackInternalImplementation
{
	private static OnDataReceivedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnDataReceivedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnDataReceivedCallbackInternal))]
	public static void EntryPoint(ref DataReceivedCallbackInfoInternal data) { }

	public static OnDataReceivedCallbackInternal get_Delegate() { }

}

