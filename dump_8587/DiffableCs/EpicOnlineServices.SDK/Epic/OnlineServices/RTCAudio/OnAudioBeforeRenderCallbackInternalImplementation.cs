namespace Epic.OnlineServices.RTCAudio;

internal static class OnAudioBeforeRenderCallbackInternalImplementation
{
	private static OnAudioBeforeRenderCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnAudioBeforeRenderCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnAudioBeforeRenderCallbackInternal))]
	public static void EntryPoint(ref AudioBeforeRenderCallbackInfoInternal data) { }

	public static OnAudioBeforeRenderCallbackInternal get_Delegate() { }

}

