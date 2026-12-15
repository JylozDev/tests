namespace Epic.OnlineServices.RTCAudio;

internal static class OnSetOutputDeviceSettingsCallbackInternalImplementation
{
	private static OnSetOutputDeviceSettingsCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnSetOutputDeviceSettingsCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnSetOutputDeviceSettingsCallbackInternal))]
	public static void EntryPoint(ref OnSetOutputDeviceSettingsCallbackInfoInternal data) { }

	public static OnSetOutputDeviceSettingsCallbackInternal get_Delegate() { }

}

