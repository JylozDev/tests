namespace Epic.OnlineServices.Sessions;

internal static class OnSessionInviteRejectedCallbackInternalImplementation
{
	private static OnSessionInviteRejectedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnSessionInviteRejectedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnSessionInviteRejectedCallbackInternal))]
	public static void EntryPoint(ref SessionInviteRejectedCallbackInfoInternal data) { }

	public static OnSessionInviteRejectedCallbackInternal get_Delegate() { }

}

