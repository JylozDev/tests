namespace Epic.OnlineServices.CustomInvites;

internal static class OnCustomInviteRejectedCallbackInternalImplementation
{
	private static OnCustomInviteRejectedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnCustomInviteRejectedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnCustomInviteRejectedCallbackInternal))]
	public static void EntryPoint(ref CustomInviteRejectedCallbackInfoInternal data) { }

	public static OnCustomInviteRejectedCallbackInternal get_Delegate() { }

}

