namespace Epic.OnlineServices.CustomInvites;

internal static class OnRequestToJoinRejectedCallbackInternalImplementation
{
	private static OnRequestToJoinRejectedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnRequestToJoinRejectedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnRequestToJoinRejectedCallbackInternal))]
	public static void EntryPoint(ref OnRequestToJoinRejectedCallbackInfoInternal data) { }

	public static OnRequestToJoinRejectedCallbackInternal get_Delegate() { }

}

