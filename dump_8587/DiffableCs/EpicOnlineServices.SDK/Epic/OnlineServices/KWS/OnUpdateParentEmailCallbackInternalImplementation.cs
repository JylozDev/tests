namespace Epic.OnlineServices.KWS;

internal static class OnUpdateParentEmailCallbackInternalImplementation
{
	private static OnUpdateParentEmailCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnUpdateParentEmailCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnUpdateParentEmailCallbackInternal))]
	public static void EntryPoint(ref UpdateParentEmailCallbackInfoInternal data) { }

	public static OnUpdateParentEmailCallbackInternal get_Delegate() { }

}

