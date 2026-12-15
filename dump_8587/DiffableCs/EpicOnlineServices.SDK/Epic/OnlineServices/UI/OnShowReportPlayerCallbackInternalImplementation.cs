namespace Epic.OnlineServices.UI;

internal static class OnShowReportPlayerCallbackInternalImplementation
{
	private static OnShowReportPlayerCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnShowReportPlayerCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnShowReportPlayerCallbackInternal))]
	public static void EntryPoint(ref OnShowReportPlayerCallbackInfoInternal data) { }

	public static OnShowReportPlayerCallbackInternal get_Delegate() { }

}

