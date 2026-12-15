namespace Epic.OnlineServices.PlayerDataStorage;

internal static class OnQueryFileCompleteCallbackInternalImplementation
{
	private static OnQueryFileCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryFileCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryFileCompleteCallbackInternal))]
	public static void EntryPoint(ref QueryFileCallbackInfoInternal data) { }

	public static OnQueryFileCompleteCallbackInternal get_Delegate() { }

}

