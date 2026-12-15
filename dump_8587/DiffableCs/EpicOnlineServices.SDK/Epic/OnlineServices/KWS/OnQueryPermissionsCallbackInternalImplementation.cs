namespace Epic.OnlineServices.KWS;

internal static class OnQueryPermissionsCallbackInternalImplementation
{
	private static OnQueryPermissionsCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryPermissionsCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryPermissionsCallbackInternal))]
	public static void EntryPoint(ref QueryPermissionsCallbackInfoInternal data) { }

	public static OnQueryPermissionsCallbackInternal get_Delegate() { }

}

