namespace Epic.OnlineServices.KWS;

internal static class OnQueryAgeGateCallbackInternalImplementation
{
	private static OnQueryAgeGateCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryAgeGateCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryAgeGateCallbackInternal))]
	public static void EntryPoint(ref QueryAgeGateCallbackInfoInternal data) { }

	public static OnQueryAgeGateCallbackInternal get_Delegate() { }

}

