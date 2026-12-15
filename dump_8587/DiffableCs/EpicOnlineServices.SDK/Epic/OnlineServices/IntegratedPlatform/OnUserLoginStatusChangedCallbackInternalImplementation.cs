namespace Epic.OnlineServices.IntegratedPlatform;

internal static class OnUserLoginStatusChangedCallbackInternalImplementation
{
	private static OnUserLoginStatusChangedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnUserLoginStatusChangedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnUserLoginStatusChangedCallbackInternal))]
	public static void EntryPoint(ref UserLoginStatusChangedCallbackInfoInternal data) { }

	public static OnUserLoginStatusChangedCallbackInternal get_Delegate() { }

}

