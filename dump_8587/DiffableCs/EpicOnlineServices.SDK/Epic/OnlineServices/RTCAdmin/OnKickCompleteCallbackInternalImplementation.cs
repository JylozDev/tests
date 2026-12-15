namespace Epic.OnlineServices.RTCAdmin;

internal static class OnKickCompleteCallbackInternalImplementation
{
	private static OnKickCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnKickCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnKickCompleteCallbackInternal))]
	public static void EntryPoint(ref KickCompleteCallbackInfoInternal data) { }

	public static OnKickCompleteCallbackInternal get_Delegate() { }

}

