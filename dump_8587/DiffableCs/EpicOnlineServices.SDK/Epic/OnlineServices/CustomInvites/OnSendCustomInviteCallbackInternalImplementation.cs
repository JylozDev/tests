namespace Epic.OnlineServices.CustomInvites;

internal static class OnSendCustomInviteCallbackInternalImplementation
{
	private static OnSendCustomInviteCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnSendCustomInviteCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnSendCustomInviteCallbackInternal))]
	public static void EntryPoint(ref SendCustomInviteCallbackInfoInternal data) { }

	public static OnSendCustomInviteCallbackInternal get_Delegate() { }

}

