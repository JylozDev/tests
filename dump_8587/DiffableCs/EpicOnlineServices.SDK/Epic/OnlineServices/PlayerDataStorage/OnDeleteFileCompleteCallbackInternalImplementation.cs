namespace Epic.OnlineServices.PlayerDataStorage;

internal static class OnDeleteFileCompleteCallbackInternalImplementation
{
	private static OnDeleteFileCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnDeleteFileCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnDeleteFileCompleteCallbackInternal))]
	public static void EntryPoint(ref DeleteFileCallbackInfoInternal data) { }

	public static OnDeleteFileCompleteCallbackInternal get_Delegate() { }

}

