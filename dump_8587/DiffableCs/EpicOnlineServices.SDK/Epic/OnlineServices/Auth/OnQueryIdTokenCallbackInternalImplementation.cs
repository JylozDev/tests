namespace Epic.OnlineServices.Auth;

internal static class OnQueryIdTokenCallbackInternalImplementation
{
	private static OnQueryIdTokenCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryIdTokenCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryIdTokenCallbackInternal))]
	public static void EntryPoint(ref QueryIdTokenCallbackInfoInternal data) { }

	public static OnQueryIdTokenCallbackInternal get_Delegate() { }

}

