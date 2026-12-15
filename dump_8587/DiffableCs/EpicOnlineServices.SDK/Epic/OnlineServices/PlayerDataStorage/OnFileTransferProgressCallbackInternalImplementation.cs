namespace Epic.OnlineServices.PlayerDataStorage;

internal static class OnFileTransferProgressCallbackInternalImplementation
{
	private static OnFileTransferProgressCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnFileTransferProgressCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnFileTransferProgressCallbackInternal))]
	public static void EntryPoint(ref FileTransferProgressCallbackInfoInternal data) { }

	public static OnFileTransferProgressCallbackInternal get_Delegate() { }

}

