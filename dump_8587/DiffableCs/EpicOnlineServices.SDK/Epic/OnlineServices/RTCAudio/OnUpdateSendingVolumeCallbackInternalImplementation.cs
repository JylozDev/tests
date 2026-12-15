namespace Epic.OnlineServices.RTCAudio;

internal static class OnUpdateSendingVolumeCallbackInternalImplementation
{
	private static OnUpdateSendingVolumeCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnUpdateSendingVolumeCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnUpdateSendingVolumeCallbackInternal))]
	public static void EntryPoint(ref UpdateSendingVolumeCallbackInfoInternal data) { }

	public static OnUpdateSendingVolumeCallbackInternal get_Delegate() { }

}

