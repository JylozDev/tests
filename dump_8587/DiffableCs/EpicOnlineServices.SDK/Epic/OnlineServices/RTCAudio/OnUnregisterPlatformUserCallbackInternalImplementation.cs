namespace Epic.OnlineServices.RTCAudio;

internal static class OnUnregisterPlatformUserCallbackInternalImplementation
{
	private static OnUnregisterPlatformUserCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnUnregisterPlatformUserCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnUnregisterPlatformUserCallbackInternal))]
	public static void EntryPoint(ref OnUnregisterPlatformUserCallbackInfoInternal data) { }

	public static OnUnregisterPlatformUserCallbackInternal get_Delegate() { }

}

