namespace Epic.OnlineServices.Friends;

internal static class OnQueryFriendsCallbackInternalImplementation
{
	private static OnQueryFriendsCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryFriendsCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryFriendsCallbackInternal))]
	public static void EntryPoint(ref QueryFriendsCallbackInfoInternal data) { }

	public static OnQueryFriendsCallbackInternal get_Delegate() { }

}

