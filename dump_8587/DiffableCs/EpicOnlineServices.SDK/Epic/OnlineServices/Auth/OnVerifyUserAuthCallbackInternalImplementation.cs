namespace Epic.OnlineServices.Auth;

internal static class OnVerifyUserAuthCallbackInternalImplementation
{
	private static OnVerifyUserAuthCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnVerifyUserAuthCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnVerifyUserAuthCallbackInternal))]
	public static void EntryPoint(ref VerifyUserAuthCallbackInfoInternal data) { }

	public static OnVerifyUserAuthCallbackInternal get_Delegate() { }

}

