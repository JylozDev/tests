namespace Epic.OnlineServices.Reports;

internal static class OnSendPlayerBehaviorReportCompleteCallbackInternalImplementation
{
	private static OnSendPlayerBehaviorReportCompleteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnSendPlayerBehaviorReportCompleteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnSendPlayerBehaviorReportCompleteCallbackInternal))]
	public static void EntryPoint(ref SendPlayerBehaviorReportCompleteCallbackInfoInternal data) { }

	public static OnSendPlayerBehaviorReportCompleteCallbackInternal get_Delegate() { }

}

