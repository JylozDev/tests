namespace Epic.OnlineServices.Sessions;

internal static class OnStartSessionCallbackInternalImplementation
{
	private static OnStartSessionCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnStartSessionCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnStartSessionCallbackInternal))]
	public static void EntryPoint(ref StartSessionCallbackInfoInternal data) { }

	public static OnStartSessionCallbackInternal get_Delegate() { }

}

