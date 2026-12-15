namespace Epic.OnlineServices.CustomInvites;

internal static class OnRejectRequestToJoinCallbackInternalImplementation
{
	private static OnRejectRequestToJoinCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnRejectRequestToJoinCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnRejectRequestToJoinCallbackInternal))]
	public static void EntryPoint(ref RejectRequestToJoinCallbackInfoInternal data) { }

	public static OnRejectRequestToJoinCallbackInternal get_Delegate() { }

}

