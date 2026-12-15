namespace Epic.OnlineServices.Connect;

internal static class OnVerifyIdTokenCallbackInternalImplementation
{
	private static OnVerifyIdTokenCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnVerifyIdTokenCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnVerifyIdTokenCallbackInternal))]
	public static void EntryPoint(ref VerifyIdTokenCallbackInfoInternal data) { }

	public static OnVerifyIdTokenCallbackInternal get_Delegate() { }

}

