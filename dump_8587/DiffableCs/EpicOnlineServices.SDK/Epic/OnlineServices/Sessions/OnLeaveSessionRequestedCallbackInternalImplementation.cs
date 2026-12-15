namespace Epic.OnlineServices.Sessions;

internal static class OnLeaveSessionRequestedCallbackInternalImplementation
{
	private static OnLeaveSessionRequestedCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnLeaveSessionRequestedCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnLeaveSessionRequestedCallbackInternal))]
	public static void EntryPoint(ref LeaveSessionRequestedCallbackInfoInternal data) { }

	public static OnLeaveSessionRequestedCallbackInternal get_Delegate() { }

}

