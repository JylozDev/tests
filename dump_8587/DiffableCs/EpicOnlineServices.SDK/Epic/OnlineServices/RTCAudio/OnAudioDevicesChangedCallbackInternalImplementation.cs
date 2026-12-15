namespace Epic.OnlineServices.RTCAudio;

internal static class OnAudioDevicesChangedCallbackInternalImplementation
{
	private static OnAudioDevicesChangedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnAudioDevicesChangedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnAudioDevicesChangedCallbackInternal))]
	public static void EntryPoint(ref AudioDevicesChangedCallbackInfoInternal data) { }

	public static OnAudioDevicesChangedCallbackInternal get_Delegate() { }

}

