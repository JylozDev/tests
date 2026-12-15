namespace Epic.OnlineServices.PlayerDataStorage;

internal static class OnWriteFileCompleteCallbackInternalImplementation
{
	private static OnWriteFileCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnWriteFileCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnWriteFileCompleteCallbackInternal))]
	public static void EntryPoint(ref WriteFileCallbackInfoInternal data) { }

	public static OnWriteFileCompleteCallbackInternal get_Delegate() { }

}

