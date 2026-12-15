namespace Epic.OnlineServices.UI;

internal static class OnShowNativeProfileCallbackInternalImplementation
{
	private static OnShowNativeProfileCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnShowNativeProfileCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnShowNativeProfileCallbackInternal))]
	public static void EntryPoint(ref ShowNativeProfileCallbackInfoInternal data) { }

	public static OnShowNativeProfileCallbackInternal get_Delegate() { }

}

