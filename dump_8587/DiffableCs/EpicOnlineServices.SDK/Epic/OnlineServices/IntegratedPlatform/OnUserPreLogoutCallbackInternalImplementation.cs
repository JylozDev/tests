namespace Epic.OnlineServices.IntegratedPlatform;

internal static class OnUserPreLogoutCallbackInternalImplementation
{
	private static OnUserPreLogoutCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnUserPreLogoutCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnUserPreLogoutCallbackInternal))]
	public static IntegratedPlatformPreLogoutAction EntryPoint(ref UserPreLogoutCallbackInfoInternal data) { }

	public static OnUserPreLogoutCallbackInternal get_Delegate() { }

}

