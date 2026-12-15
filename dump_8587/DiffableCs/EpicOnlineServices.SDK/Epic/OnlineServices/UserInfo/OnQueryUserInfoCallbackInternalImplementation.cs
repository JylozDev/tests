namespace Epic.OnlineServices.UserInfo;

internal static class OnQueryUserInfoCallbackInternalImplementation
{
	private static OnQueryUserInfoCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryUserInfoCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryUserInfoCallbackInternal))]
	public static void EntryPoint(ref QueryUserInfoCallbackInfoInternal data) { }

	public static OnQueryUserInfoCallbackInternal get_Delegate() { }

}

