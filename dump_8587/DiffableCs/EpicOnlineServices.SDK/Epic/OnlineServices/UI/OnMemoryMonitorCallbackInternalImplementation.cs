namespace Epic.OnlineServices.UI;

internal static class OnMemoryMonitorCallbackInternalImplementation
{
	private static OnMemoryMonitorCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnMemoryMonitorCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnMemoryMonitorCallbackInternal))]
	public static void EntryPoint(ref MemoryMonitorCallbackInfoInternal data) { }

	public static OnMemoryMonitorCallbackInternal get_Delegate() { }

}

