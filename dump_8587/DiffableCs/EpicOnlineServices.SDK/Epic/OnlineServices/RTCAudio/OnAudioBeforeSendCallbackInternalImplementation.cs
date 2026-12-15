namespace Epic.OnlineServices.RTCAudio;

internal static class OnAudioBeforeSendCallbackInternalImplementation
{
	private static OnAudioBeforeSendCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnAudioBeforeSendCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnAudioBeforeSendCallbackInternal))]
	public static void EntryPoint(ref AudioBeforeSendCallbackInfoInternal data) { }

	public static OnAudioBeforeSendCallbackInternal get_Delegate() { }

}

