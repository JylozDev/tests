namespace Epic.OnlineServices.PlayerDataStorage;

internal static class OnDuplicateFileCompleteCallbackInternalImplementation
{
	private static OnDuplicateFileCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnDuplicateFileCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnDuplicateFileCompleteCallbackInternal))]
	public static void EntryPoint(ref DuplicateFileCallbackInfoInternal data) { }

	public static OnDuplicateFileCompleteCallbackInternal get_Delegate() { }

}

