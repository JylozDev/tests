namespace Epic.OnlineServices.UI;

internal static class OnHideFriendsCallbackInternalImplementation
{
	private static OnHideFriendsCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnHideFriendsCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnHideFriendsCallbackInternal))]
	public static void EntryPoint(ref HideFriendsCallbackInfoInternal data) { }

	public static OnHideFriendsCallbackInternal get_Delegate() { }

}

