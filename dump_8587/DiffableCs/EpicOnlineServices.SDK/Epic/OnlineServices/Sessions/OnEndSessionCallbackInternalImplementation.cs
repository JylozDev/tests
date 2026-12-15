namespace Epic.OnlineServices.Sessions;

internal static class OnEndSessionCallbackInternalImplementation
{
	private static OnEndSessionCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnEndSessionCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnEndSessionCallbackInternal))]
	public static void EntryPoint(ref EndSessionCallbackInfoInternal data) { }

	public static OnEndSessionCallbackInternal get_Delegate() { }

}

