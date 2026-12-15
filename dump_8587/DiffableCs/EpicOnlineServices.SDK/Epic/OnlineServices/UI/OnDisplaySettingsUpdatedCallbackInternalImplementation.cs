namespace Epic.OnlineServices.UI;

internal static class OnDisplaySettingsUpdatedCallbackInternalImplementation
{
	private static OnDisplaySettingsUpdatedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnDisplaySettingsUpdatedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnDisplaySettingsUpdatedCallbackInternal))]
	public static void EntryPoint(ref OnDisplaySettingsUpdatedCallbackInfoInternal data) { }

	public static OnDisplaySettingsUpdatedCallbackInternal get_Delegate() { }

}

