namespace Epic.OnlineServices.CustomInvites;

internal static class OnCustomInviteReceivedCallbackInternalImplementation
{
	private static OnCustomInviteReceivedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnCustomInviteReceivedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnCustomInviteReceivedCallbackInternal))]
	public static void EntryPoint(ref OnCustomInviteReceivedCallbackInfoInternal data) { }

	public static OnCustomInviteReceivedCallbackInternal get_Delegate() { }

}

