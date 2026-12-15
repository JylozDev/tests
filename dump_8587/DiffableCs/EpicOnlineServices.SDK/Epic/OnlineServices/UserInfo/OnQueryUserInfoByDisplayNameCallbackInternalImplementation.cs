namespace Epic.OnlineServices.UserInfo;

internal static class OnQueryUserInfoByDisplayNameCallbackInternalImplementation
{
	private static OnQueryUserInfoByDisplayNameCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryUserInfoByDisplayNameCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryUserInfoByDisplayNameCallbackInternal))]
	public static void EntryPoint(ref QueryUserInfoByDisplayNameCallbackInfoInternal data) { }

	public static OnQueryUserInfoByDisplayNameCallbackInternal get_Delegate() { }

}

