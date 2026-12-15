namespace Epic.OnlineServices.Sessions;

internal static class OnSessionInviteAcceptedCallbackInternalImplementation
{
	private static OnSessionInviteAcceptedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnSessionInviteAcceptedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnSessionInviteAcceptedCallbackInternal))]
	public static void EntryPoint(ref SessionInviteAcceptedCallbackInfoInternal data) { }

	public static OnSessionInviteAcceptedCallbackInternal get_Delegate() { }

}

