namespace Epic.OnlineServices.Sessions;

internal static class OnQueryInvitesCallbackInternalImplementation
{
	private static OnQueryInvitesCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryInvitesCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryInvitesCallbackInternal))]
	public static void EntryPoint(ref QueryInvitesCallbackInfoInternal data) { }

	public static OnQueryInvitesCallbackInternal get_Delegate() { }

}

