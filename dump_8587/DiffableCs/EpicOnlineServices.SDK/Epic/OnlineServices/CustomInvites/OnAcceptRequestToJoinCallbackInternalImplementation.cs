namespace Epic.OnlineServices.CustomInvites;

internal static class OnAcceptRequestToJoinCallbackInternalImplementation
{
	private static OnAcceptRequestToJoinCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnAcceptRequestToJoinCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnAcceptRequestToJoinCallbackInternal))]
	public static void EntryPoint(ref AcceptRequestToJoinCallbackInfoInternal data) { }

	public static OnAcceptRequestToJoinCallbackInternal get_Delegate() { }

}

