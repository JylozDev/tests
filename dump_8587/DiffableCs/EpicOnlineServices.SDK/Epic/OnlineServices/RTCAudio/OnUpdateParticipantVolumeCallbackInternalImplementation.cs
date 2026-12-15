namespace Epic.OnlineServices.RTCAudio;

internal static class OnUpdateParticipantVolumeCallbackInternalImplementation
{
	private static OnUpdateParticipantVolumeCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnUpdateParticipantVolumeCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnUpdateParticipantVolumeCallbackInternal))]
	public static void EntryPoint(ref UpdateParticipantVolumeCallbackInfoInternal data) { }

	public static OnUpdateParticipantVolumeCallbackInternal get_Delegate() { }

}

