namespace Epic.OnlineServices.UserInfo;

internal static class OnQueryUserInfoByExternalAccountCallbackInternalImplementation
{
	private static OnQueryUserInfoByExternalAccountCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryUserInfoByExternalAccountCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryUserInfoByExternalAccountCallbackInternal))]
	public static void EntryPoint(ref QueryUserInfoByExternalAccountCallbackInfoInternal data) { }

	public static OnQueryUserInfoByExternalAccountCallbackInternal get_Delegate() { }

}

