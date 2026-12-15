namespace Epic.OnlineServices.RTCAudio;

internal static class OnAudioOutputStateCallbackInternalImplementation
{
	private static OnAudioOutputStateCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnAudioOutputStateCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnAudioOutputStateCallbackInternal))]
	public static void EntryPoint(ref AudioOutputStateCallbackInfoInternal data) { }

	public static OnAudioOutputStateCallbackInternal get_Delegate() { }

}

