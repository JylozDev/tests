namespace Epic.OnlineServices.Friends;

internal static class OnAcceptInviteCallbackInternalImplementation
{
	private static OnAcceptInviteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnAcceptInviteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnAcceptInviteCallbackInternal))]
	public static void EntryPoint(ref AcceptInviteCallbackInfoInternal data) { }

	public static OnAcceptInviteCallbackInternal get_Delegate() { }

}

