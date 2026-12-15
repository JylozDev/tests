namespace Epic.OnlineServices.Connect;

internal static class OnLoginCallbackInternalImplementation
{
	private static OnLoginCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnLoginCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnLoginCallbackInternal))]
	public static void EntryPoint(ref LoginCallbackInfoInternal data) { }

	public static OnLoginCallbackInternal get_Delegate() { }

}

