namespace Epic.OnlineServices.Friends;

internal static class OnBlockedUsersUpdateCallbackInternalImplementation
{
	private static OnBlockedUsersUpdateCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnBlockedUsersUpdateCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnBlockedUsersUpdateCallbackInternal))]
	public static void EntryPoint(ref OnBlockedUsersUpdateInfoInternal data) { }

	public static OnBlockedUsersUpdateCallbackInternal get_Delegate() { }

}

