namespace Epic.OnlineServices.CustomInvites;

internal static class OnRequestToJoinReceivedCallbackInternalImplementation
{
	private static OnRequestToJoinReceivedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnRequestToJoinReceivedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnRequestToJoinReceivedCallbackInternal))]
	public static void EntryPoint(ref RequestToJoinReceivedCallbackInfoInternal data) { }

	public static OnRequestToJoinReceivedCallbackInternal get_Delegate() { }

}

