namespace Epic.OnlineServices.Sessions;

internal static class OnSendInviteCallbackInternalImplementation
{
	private static OnSendInviteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnSendInviteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnSendInviteCallbackInternal))]
	public static void EntryPoint(ref SendInviteCallbackInfoInternal data) { }

	public static OnSendInviteCallbackInternal get_Delegate() { }

}

