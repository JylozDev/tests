namespace Epic.OnlineServices.PlayerDataStorage;

internal static class OnQueryFileListCompleteCallbackInternalImplementation
{
	private static OnQueryFileListCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryFileListCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryFileListCompleteCallbackInternal))]
	public static void EntryPoint(ref QueryFileListCallbackInfoInternal data) { }

	public static OnQueryFileListCompleteCallbackInternal get_Delegate() { }

}

