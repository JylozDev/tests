namespace Epic.OnlineServices.Connect;

internal static class OnLogoutCallbackInternalImplementation
{
	private static OnLogoutCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnLogoutCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnLogoutCallbackInternal))]
	public static void EntryPoint(ref LogoutCallbackInfoInternal data) { }

	public static OnLogoutCallbackInternal get_Delegate() { }

}

