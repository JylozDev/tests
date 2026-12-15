namespace Epic.OnlineServices.PlayerDataStorage;

internal static class OnWriteFileDataCallbackInternalImplementation
{
	private static OnWriteFileDataCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnWriteFileDataCallbackInternal Delegate
	{
		 get { } //Length: 328
	}

	[MonoPInvokeCallback(typeof(OnWriteFileDataCallbackInternal))]
	public static WriteResult EntryPoint(ref WriteFileDataCallbackInfoInternal data, IntPtr outDataBuffer, out uint outDataWritten) { }

	public static OnWriteFileDataCallbackInternal get_Delegate() { }

}

