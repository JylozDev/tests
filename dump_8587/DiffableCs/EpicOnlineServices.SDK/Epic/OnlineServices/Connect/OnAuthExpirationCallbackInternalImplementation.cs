namespace Epic.OnlineServices.Connect;

internal static class OnAuthExpirationCallbackInternalImplementation
{
	private static OnAuthExpirationCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnAuthExpirationCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnAuthExpirationCallbackInternal))]
	public static void EntryPoint(ref AuthExpirationCallbackInfoInternal data) { }

	public static OnAuthExpirationCallbackInternal get_Delegate() { }

}

