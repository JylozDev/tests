namespace Epic.OnlineServices.AntiCheatClient;

internal static class OnClientIntegrityViolatedCallbackInternalImplementation
{
	private static OnClientIntegrityViolatedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnClientIntegrityViolatedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnClientIntegrityViolatedCallbackInternal))]
	public static void EntryPoint(ref OnClientIntegrityViolatedCallbackInfoInternal data) { }

	public static OnClientIntegrityViolatedCallbackInternal get_Delegate() { }

}

