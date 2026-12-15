namespace Epic.OnlineServices.Connect;

internal static class OnCreateDeviceIdCallbackInternalImplementation
{
	private static OnCreateDeviceIdCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnCreateDeviceIdCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnCreateDeviceIdCallbackInternal))]
	public static void EntryPoint(ref CreateDeviceIdCallbackInfoInternal data) { }

	public static OnCreateDeviceIdCallbackInternal get_Delegate() { }

}

