namespace Epic.OnlineServices.Sessions;

internal static class OnUpdateSessionCallbackInternalImplementation
{
	private static OnUpdateSessionCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnUpdateSessionCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnUpdateSessionCallbackInternal))]
	public static void EntryPoint(ref UpdateSessionCallbackInfoInternal data) { }

	public static OnUpdateSessionCallbackInternal get_Delegate() { }

}

