namespace Epic.OnlineServices.Stats;

internal static class OnIngestStatCompleteCallbackInternalImplementation
{
	private static OnIngestStatCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnIngestStatCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnIngestStatCompleteCallbackInternal))]
	public static void EntryPoint(ref IngestStatCompleteCallbackInfoInternal data) { }

	public static OnIngestStatCompleteCallbackInternal get_Delegate() { }

}

