namespace Epic.OnlineServices.Sessions;

internal static class OnRegisterPlayersCallbackInternalImplementation
{
	private static OnRegisterPlayersCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnRegisterPlayersCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnRegisterPlayersCallbackInternal))]
	public static void EntryPoint(ref RegisterPlayersCallbackInfoInternal data) { }

	public static OnRegisterPlayersCallbackInternal get_Delegate() { }

}

