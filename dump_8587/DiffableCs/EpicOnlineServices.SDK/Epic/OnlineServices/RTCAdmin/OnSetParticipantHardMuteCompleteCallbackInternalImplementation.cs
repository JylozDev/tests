namespace Epic.OnlineServices.RTCAdmin;

internal static class OnSetParticipantHardMuteCompleteCallbackInternalImplementation
{
	private static OnSetParticipantHardMuteCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnSetParticipantHardMuteCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnSetParticipantHardMuteCompleteCallbackInternal))]
	public static void EntryPoint(ref SetParticipantHardMuteCompleteCallbackInfoInternal data) { }

	public static OnSetParticipantHardMuteCompleteCallbackInternal get_Delegate() { }

}

