namespace Epic.OnlineServices.RTCAudio;

internal static class OnParticipantUpdatedCallbackInternalImplementation
{
	private static OnParticipantUpdatedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnParticipantUpdatedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnParticipantUpdatedCallbackInternal))]
	public static void EntryPoint(ref ParticipantUpdatedCallbackInfoInternal data) { }

	public static OnParticipantUpdatedCallbackInternal get_Delegate() { }

}

