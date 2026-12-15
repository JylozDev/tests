namespace Epic.OnlineServices.Connect;

internal static class OnCreateUserCallbackInternalImplementation
{
	private static OnCreateUserCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnCreateUserCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnCreateUserCallbackInternal))]
	public static void EntryPoint(ref CreateUserCallbackInfoInternal data) { }

	public static OnCreateUserCallbackInternal get_Delegate() { }

}

