namespace Epic.OnlineServices.RTCAudio;

internal static class OnSetInputDeviceSettingsCallbackInternalImplementation
{
	private static OnSetInputDeviceSettingsCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnSetInputDeviceSettingsCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnSetInputDeviceSettingsCallbackInternal))]
	public static void EntryPoint(ref OnSetInputDeviceSettingsCallbackInfoInternal data) { }

	public static OnSetInputDeviceSettingsCallbackInternal get_Delegate() { }

}

