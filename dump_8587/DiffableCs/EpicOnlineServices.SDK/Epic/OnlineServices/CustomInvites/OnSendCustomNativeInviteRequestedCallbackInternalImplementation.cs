namespace Epic.OnlineServices.CustomInvites;

internal static class OnSendCustomNativeInviteRequestedCallbackInternalImplementation
{
	private static OnSendCustomNativeInviteRequestedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnSendCustomNativeInviteRequestedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnSendCustomNativeInviteRequestedCallbackInternal))]
	public static void EntryPoint(ref SendCustomNativeInviteRequestedCallbackInfoInternal data) { }

	public static OnSendCustomNativeInviteRequestedCallbackInternal get_Delegate() { }

}

