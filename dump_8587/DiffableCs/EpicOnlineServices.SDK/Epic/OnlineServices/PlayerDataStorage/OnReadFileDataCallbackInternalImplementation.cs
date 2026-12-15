namespace Epic.OnlineServices.PlayerDataStorage;

internal static class OnReadFileDataCallbackInternalImplementation
{
	private static OnReadFileDataCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnReadFileDataCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnReadFileDataCallbackInternal))]
	public static ReadResult EntryPoint(ref ReadFileDataCallbackInfoInternal data) { }

	public static OnReadFileDataCallbackInternal get_Delegate() { }

}

