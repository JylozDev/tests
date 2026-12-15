namespace Epic.OnlineServices.UI;

internal static class OnShowFriendsCallbackInternalImplementation
{
	private static OnShowFriendsCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnShowFriendsCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnShowFriendsCallbackInternal))]
	public static void EntryPoint(ref ShowFriendsCallbackInfoInternal data) { }

	public static OnShowFriendsCallbackInternal get_Delegate() { }

}

