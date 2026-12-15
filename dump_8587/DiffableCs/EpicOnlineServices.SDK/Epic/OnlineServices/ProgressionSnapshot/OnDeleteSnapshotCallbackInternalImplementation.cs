namespace Epic.OnlineServices.ProgressionSnapshot;

internal static class OnDeleteSnapshotCallbackInternalImplementation
{
	private static OnDeleteSnapshotCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnDeleteSnapshotCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnDeleteSnapshotCallbackInternal))]
	public static void EntryPoint(ref DeleteSnapshotCallbackInfoInternal data) { }

	public static OnDeleteSnapshotCallbackInternal get_Delegate() { }

}

