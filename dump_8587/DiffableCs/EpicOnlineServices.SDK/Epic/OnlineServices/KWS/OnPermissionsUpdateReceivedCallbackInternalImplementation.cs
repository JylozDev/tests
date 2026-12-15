namespace Epic.OnlineServices.KWS;

internal static class OnPermissionsUpdateReceivedCallbackInternalImplementation
{
	private static OnPermissionsUpdateReceivedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnPermissionsUpdateReceivedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnPermissionsUpdateReceivedCallbackInternal))]
	public static void EntryPoint(ref PermissionsUpdateReceivedCallbackInfoInternal data) { }

	public static OnPermissionsUpdateReceivedCallbackInternal get_Delegate() { }

}

