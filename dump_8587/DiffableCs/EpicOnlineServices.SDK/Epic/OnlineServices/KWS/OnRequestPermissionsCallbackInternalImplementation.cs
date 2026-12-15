namespace Epic.OnlineServices.KWS;

internal static class OnRequestPermissionsCallbackInternalImplementation
{
	private static OnRequestPermissionsCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnRequestPermissionsCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnRequestPermissionsCallbackInternal))]
	public static void EntryPoint(ref RequestPermissionsCallbackInfoInternal data) { }

	public static OnRequestPermissionsCallbackInternal get_Delegate() { }

}

