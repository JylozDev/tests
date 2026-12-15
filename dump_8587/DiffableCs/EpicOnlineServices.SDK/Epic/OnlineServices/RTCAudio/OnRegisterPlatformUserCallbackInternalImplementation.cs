namespace Epic.OnlineServices.RTCAudio;

internal static class OnRegisterPlatformUserCallbackInternalImplementation
{
	private static OnRegisterPlatformUserCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnRegisterPlatformUserCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnRegisterPlatformUserCallbackInternal))]
	public static void EntryPoint(ref OnRegisterPlatformUserCallbackInfoInternal data) { }

	public static OnRegisterPlatformUserCallbackInternal get_Delegate() { }

}

