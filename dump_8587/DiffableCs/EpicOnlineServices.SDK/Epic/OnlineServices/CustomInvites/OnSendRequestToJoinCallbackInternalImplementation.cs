namespace Epic.OnlineServices.CustomInvites;

internal static class OnSendRequestToJoinCallbackInternalImplementation
{
	private static OnSendRequestToJoinCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnSendRequestToJoinCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnSendRequestToJoinCallbackInternal))]
	public static void EntryPoint(ref SendRequestToJoinCallbackInfoInternal data) { }

	public static OnSendRequestToJoinCallbackInternal get_Delegate() { }

}

