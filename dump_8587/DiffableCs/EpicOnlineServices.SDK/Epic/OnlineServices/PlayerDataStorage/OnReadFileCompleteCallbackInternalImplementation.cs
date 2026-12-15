namespace Epic.OnlineServices.PlayerDataStorage;

internal static class OnReadFileCompleteCallbackInternalImplementation
{
	private static OnReadFileCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnReadFileCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnReadFileCompleteCallbackInternal))]
	public static void EntryPoint(ref ReadFileCallbackInfoInternal data) { }

	public static OnReadFileCompleteCallbackInternal get_Delegate() { }

}

