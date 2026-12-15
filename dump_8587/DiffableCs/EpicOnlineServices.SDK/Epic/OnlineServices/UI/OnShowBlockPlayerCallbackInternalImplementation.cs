namespace Epic.OnlineServices.UI;

internal static class OnShowBlockPlayerCallbackInternalImplementation
{
	private static OnShowBlockPlayerCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnShowBlockPlayerCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnShowBlockPlayerCallbackInternal))]
	public static void EntryPoint(ref OnShowBlockPlayerCallbackInfoInternal data) { }

	public static OnShowBlockPlayerCallbackInternal get_Delegate() { }

}

