namespace Epic.OnlineServices.Sessions;

internal static class OnJoinSessionCallbackInternalImplementation
{
	private static OnJoinSessionCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnJoinSessionCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnJoinSessionCallbackInternal))]
	public static void EntryPoint(ref JoinSessionCallbackInfoInternal data) { }

	public static OnJoinSessionCallbackInternal get_Delegate() { }

}

