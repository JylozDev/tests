namespace Epic.OnlineServices.Connect;

internal static class OnLinkAccountCallbackInternalImplementation
{
	private static OnLinkAccountCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnLinkAccountCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnLinkAccountCallbackInternal))]
	public static void EntryPoint(ref LinkAccountCallbackInfoInternal data) { }

	public static OnLinkAccountCallbackInternal get_Delegate() { }

}

