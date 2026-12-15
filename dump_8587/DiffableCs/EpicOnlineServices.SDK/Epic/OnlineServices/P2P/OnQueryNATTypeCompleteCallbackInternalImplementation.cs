namespace Epic.OnlineServices.P2P;

internal static class OnQueryNATTypeCompleteCallbackInternalImplementation
{
	private static OnQueryNATTypeCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryNATTypeCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryNATTypeCompleteCallbackInternal))]
	public static void EntryPoint(ref OnQueryNATTypeCompleteInfoInternal data) { }

	public static OnQueryNATTypeCompleteCallbackInternal get_Delegate() { }

}

