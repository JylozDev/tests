namespace Epic.OnlineServices.Sessions;

internal static class OnUnregisterPlayersCallbackInternalImplementation
{
	private static OnUnregisterPlayersCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnUnregisterPlayersCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnUnregisterPlayersCallbackInternal))]
	public static void EntryPoint(ref UnregisterPlayersCallbackInfoInternal data) { }

	public static OnUnregisterPlayersCallbackInternal get_Delegate() { }

}

