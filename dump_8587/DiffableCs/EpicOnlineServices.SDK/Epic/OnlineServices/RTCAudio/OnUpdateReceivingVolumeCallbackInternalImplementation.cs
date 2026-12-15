namespace Epic.OnlineServices.RTCAudio;

internal static class OnUpdateReceivingVolumeCallbackInternalImplementation
{
	private static OnUpdateReceivingVolumeCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnUpdateReceivingVolumeCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnUpdateReceivingVolumeCallbackInternal))]
	public static void EntryPoint(ref UpdateReceivingVolumeCallbackInfoInternal data) { }

	public static OnUpdateReceivingVolumeCallbackInternal get_Delegate() { }

}

