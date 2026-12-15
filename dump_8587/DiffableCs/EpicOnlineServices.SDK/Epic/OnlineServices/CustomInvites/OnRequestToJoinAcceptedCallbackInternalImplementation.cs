namespace Epic.OnlineServices.CustomInvites;

internal static class OnRequestToJoinAcceptedCallbackInternalImplementation
{
	private static OnRequestToJoinAcceptedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnRequestToJoinAcceptedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnRequestToJoinAcceptedCallbackInternal))]
	public static void EntryPoint(ref OnRequestToJoinAcceptedCallbackInfoInternal data) { }

	public static OnRequestToJoinAcceptedCallbackInternal get_Delegate() { }

}

