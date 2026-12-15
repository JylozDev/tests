namespace Epic.OnlineServices.RTC;

internal static class OnParticipantStatusChangedCallbackInternalImplementation
{
	private static OnParticipantStatusChangedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnParticipantStatusChangedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnParticipantStatusChangedCallbackInternal))]
	public static void EntryPoint(ref ParticipantStatusChangedCallbackInfoInternal data) { }

	public static OnParticipantStatusChangedCallbackInternal get_Delegate() { }

}

