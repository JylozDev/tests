namespace Epic.OnlineServices.RTC;

internal static class OnDisconnectedCallbackInternalImplementation
{
	private static OnDisconnectedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnDisconnectedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnDisconnectedCallbackInternal))]
	public static void EntryPoint(ref DisconnectedCallbackInfoInternal data) { }

	public static OnDisconnectedCallbackInternal get_Delegate() { }

}

