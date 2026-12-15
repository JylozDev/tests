namespace Epic.OnlineServices.UI;

internal static class OnScreenKeyboardRequestedCallbackInternalImplementation
{
	private static OnScreenKeyboardRequestedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnScreenKeyboardRequestedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnScreenKeyboardRequestedCallbackInternal))]
	public static void EntryPoint(ref OnScreenKeyboardRequestedCallbackInfoInternal data) { }

	public static OnScreenKeyboardRequestedCallbackInternal get_Delegate() { }

}

