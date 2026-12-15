namespace Epic.OnlineServices.CustomInvites;

internal static class OnRequestToJoinResponseReceivedCallbackInternalImplementation
{
	private static OnRequestToJoinResponseReceivedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnRequestToJoinResponseReceivedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnRequestToJoinResponseReceivedCallbackInternal))]
	public static void EntryPoint(ref RequestToJoinResponseReceivedCallbackInfoInternal data) { }

	public static OnRequestToJoinResponseReceivedCallbackInternal get_Delegate() { }

}

