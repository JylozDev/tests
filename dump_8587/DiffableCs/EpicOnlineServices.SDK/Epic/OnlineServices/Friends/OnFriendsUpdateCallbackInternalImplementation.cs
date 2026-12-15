namespace Epic.OnlineServices.Friends;

internal static class OnFriendsUpdateCallbackInternalImplementation
{
	private static OnFriendsUpdateCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnFriendsUpdateCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnFriendsUpdateCallbackInternal))]
	public static void EntryPoint(ref OnFriendsUpdateInfoInternal data) { }

	public static OnFriendsUpdateCallbackInternal get_Delegate() { }

}

