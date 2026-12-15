namespace Epic.OnlineServices.Auth;

internal static class OnCancelLoginCallbackInternalImplementation
{
	private static OnCancelLoginCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnCancelLoginCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnCancelLoginCallbackInternal))]
	public static void EntryPoint(ref CancelLoginCallbackInfoInternal data) { }

	public static OnCancelLoginCallbackInternal get_Delegate() { }

}

