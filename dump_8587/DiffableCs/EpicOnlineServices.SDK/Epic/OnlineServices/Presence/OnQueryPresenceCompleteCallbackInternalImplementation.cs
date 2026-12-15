namespace Epic.OnlineServices.Presence;

internal static class OnQueryPresenceCompleteCallbackInternalImplementation
{
	private static OnQueryPresenceCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryPresenceCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryPresenceCompleteCallbackInternal))]
	public static void EntryPoint(ref QueryPresenceCallbackInfoInternal data) { }

	public static OnQueryPresenceCompleteCallbackInternal get_Delegate() { }

}

