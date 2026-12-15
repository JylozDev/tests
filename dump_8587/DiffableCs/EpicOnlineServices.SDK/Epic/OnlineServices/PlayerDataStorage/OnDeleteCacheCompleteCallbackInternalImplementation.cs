namespace Epic.OnlineServices.PlayerDataStorage;

internal static class OnDeleteCacheCompleteCallbackInternalImplementation
{
	private static OnDeleteCacheCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnDeleteCacheCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnDeleteCacheCompleteCallbackInternal))]
	public static void EntryPoint(ref DeleteCacheCallbackInfoInternal data) { }

	public static OnDeleteCacheCompleteCallbackInternal get_Delegate() { }

}

