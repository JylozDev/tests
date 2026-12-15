namespace Epic.OnlineServices.Sessions;

internal static class OnJoinSessionAcceptedCallbackInternalImplementation
{
	private static OnJoinSessionAcceptedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnJoinSessionAcceptedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnJoinSessionAcceptedCallbackInternal))]
	public static void EntryPoint(ref JoinSessionAcceptedCallbackInfoInternal data) { }

	public static OnJoinSessionAcceptedCallbackInternal get_Delegate() { }

}

