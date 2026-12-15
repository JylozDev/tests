namespace Epic.OnlineServices.Connect;

internal static class OnUnlinkAccountCallbackInternalImplementation
{
	private static OnUnlinkAccountCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnUnlinkAccountCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnUnlinkAccountCallbackInternal))]
	public static void EntryPoint(ref UnlinkAccountCallbackInfoInternal data) { }

	public static OnUnlinkAccountCallbackInternal get_Delegate() { }

}

