namespace Epic.OnlineServices.Connect;

internal static class OnLoginStatusChangedCallbackInternalImplementation
{
	private static OnLoginStatusChangedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnLoginStatusChangedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnLoginStatusChangedCallbackInternal))]
	public static void EntryPoint(ref LoginStatusChangedCallbackInfoInternal data) { }

	public static OnLoginStatusChangedCallbackInternal get_Delegate() { }

}

