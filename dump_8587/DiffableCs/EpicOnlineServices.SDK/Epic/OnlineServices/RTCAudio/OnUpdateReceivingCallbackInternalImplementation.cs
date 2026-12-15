namespace Epic.OnlineServices.RTCAudio;

internal static class OnUpdateReceivingCallbackInternalImplementation
{
	private static OnUpdateReceivingCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnUpdateReceivingCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnUpdateReceivingCallbackInternal))]
	public static void EntryPoint(ref UpdateReceivingCallbackInfoInternal data) { }

	public static OnUpdateReceivingCallbackInternal get_Delegate() { }

}

