namespace Epic.OnlineServices.RTCAudio;

internal static class OnAudioInputStateCallbackInternalImplementation
{
	private static OnAudioInputStateCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnAudioInputStateCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnAudioInputStateCallbackInternal))]
	public static void EntryPoint(ref AudioInputStateCallbackInfoInternal data) { }

	public static OnAudioInputStateCallbackInternal get_Delegate() { }

}

