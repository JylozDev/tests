namespace Epic.OnlineServices.Sessions;

internal static class OnSendSessionNativeInviteRequestedCallbackInternalImplementation
{
	private static OnSendSessionNativeInviteRequestedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnSendSessionNativeInviteRequestedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnSendSessionNativeInviteRequestedCallbackInternal))]
	public static void EntryPoint(ref SendSessionNativeInviteRequestedCallbackInfoInternal data) { }

	public static OnSendSessionNativeInviteRequestedCallbackInternal get_Delegate() { }

}

