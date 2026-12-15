namespace Epic.OnlineServices.RTCAudio;

internal static class OnUpdateSendingCallbackInternalImplementation
{
	private static OnUpdateSendingCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnUpdateSendingCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnUpdateSendingCallbackInternal))]
	public static void EntryPoint(ref UpdateSendingCallbackInfoInternal data) { }

	public static OnUpdateSendingCallbackInternal get_Delegate() { }

}

