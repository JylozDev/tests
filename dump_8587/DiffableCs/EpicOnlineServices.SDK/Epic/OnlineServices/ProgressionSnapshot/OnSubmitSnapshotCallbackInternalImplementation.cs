namespace Epic.OnlineServices.ProgressionSnapshot;

internal static class OnSubmitSnapshotCallbackInternalImplementation
{
	private static OnSubmitSnapshotCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnSubmitSnapshotCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnSubmitSnapshotCallbackInternal))]
	public static void EntryPoint(ref SubmitSnapshotCallbackInfoInternal data) { }

	public static OnSubmitSnapshotCallbackInternal get_Delegate() { }

}

