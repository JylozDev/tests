namespace Epic.OnlineServices.Mods;

internal static class OnUpdateModCallbackInternalImplementation
{
	private static OnUpdateModCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnUpdateModCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnUpdateModCallbackInternal))]
	public static void EntryPoint(ref UpdateModCallbackInfoInternal data) { }

	public static OnUpdateModCallbackInternal get_Delegate() { }

}

