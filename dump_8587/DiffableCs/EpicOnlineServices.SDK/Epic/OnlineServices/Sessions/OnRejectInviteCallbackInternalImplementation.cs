namespace Epic.OnlineServices.Sessions;

internal static class OnRejectInviteCallbackInternalImplementation
{
	private static OnRejectInviteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnRejectInviteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnRejectInviteCallbackInternal))]
	public static void EntryPoint(ref RejectInviteCallbackInfoInternal data) { }

	public static OnRejectInviteCallbackInternal get_Delegate() { }

}

