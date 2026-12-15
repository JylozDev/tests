namespace Epic.OnlineServices.Presence;

internal static class SetPresenceCompleteCallbackInternalImplementation
{
	private static SetPresenceCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static SetPresenceCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(SetPresenceCompleteCallbackInternal))]
	public static void EntryPoint(ref SetPresenceCallbackInfoInternal data) { }

	public static SetPresenceCompleteCallbackInternal get_Delegate() { }

}

