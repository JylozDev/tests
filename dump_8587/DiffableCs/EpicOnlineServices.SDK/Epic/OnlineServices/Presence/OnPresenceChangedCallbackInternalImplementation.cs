namespace Epic.OnlineServices.Presence;

internal static class OnPresenceChangedCallbackInternalImplementation
{
	private static OnPresenceChangedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnPresenceChangedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnPresenceChangedCallbackInternal))]
	public static void EntryPoint(ref PresenceChangedCallbackInfoInternal data) { }

	public static OnPresenceChangedCallbackInternal get_Delegate() { }

}

