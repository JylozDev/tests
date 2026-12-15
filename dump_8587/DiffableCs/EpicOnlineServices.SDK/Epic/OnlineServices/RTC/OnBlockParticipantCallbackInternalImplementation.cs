namespace Epic.OnlineServices.RTC;

internal static class OnBlockParticipantCallbackInternalImplementation
{
	private static OnBlockParticipantCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnBlockParticipantCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnBlockParticipantCallbackInternal))]
	public static void EntryPoint(ref BlockParticipantCallbackInfoInternal data) { }

	public static OnBlockParticipantCallbackInternal get_Delegate() { }

}

