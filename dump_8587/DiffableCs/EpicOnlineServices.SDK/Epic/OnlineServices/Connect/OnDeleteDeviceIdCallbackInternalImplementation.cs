namespace Epic.OnlineServices.Connect;

internal static class OnDeleteDeviceIdCallbackInternalImplementation
{
	private static OnDeleteDeviceIdCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnDeleteDeviceIdCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnDeleteDeviceIdCallbackInternal))]
	public static void EntryPoint(ref DeleteDeviceIdCallbackInfoInternal data) { }

	public static OnDeleteDeviceIdCallbackInternal get_Delegate() { }

}

