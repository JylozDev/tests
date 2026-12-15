namespace Epic.OnlineServices.CustomInvites;

internal static class OnCustomInviteAcceptedCallbackInternalImplementation
{
	private static OnCustomInviteAcceptedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnCustomInviteAcceptedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnCustomInviteAcceptedCallbackInternal))]
	public static void EntryPoint(ref OnCustomInviteAcceptedCallbackInfoInternal data) { }

	public static OnCustomInviteAcceptedCallbackInternal get_Delegate() { }

}

