namespace Epic.OnlineServices.Sessions;

internal static class OnDestroySessionCallbackInternalImplementation
{
	private static OnDestroySessionCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnDestroySessionCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnDestroySessionCallbackInternal))]
	public static void EntryPoint(ref DestroySessionCallbackInfoInternal data) { }

	public static OnDestroySessionCallbackInternal get_Delegate() { }

}

