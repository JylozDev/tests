namespace Epic.OnlineServices.Sessions;

internal static class OnSessionInviteReceivedCallbackInternalImplementation
{
	private static OnSessionInviteReceivedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnSessionInviteReceivedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnSessionInviteReceivedCallbackInternal))]
	public static void EntryPoint(ref SessionInviteReceivedCallbackInfoInternal data) { }

	public static OnSessionInviteReceivedCallbackInternal get_Delegate() { }

}

