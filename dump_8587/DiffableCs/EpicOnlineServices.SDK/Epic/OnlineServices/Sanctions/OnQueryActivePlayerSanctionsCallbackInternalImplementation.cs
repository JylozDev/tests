namespace Epic.OnlineServices.Sanctions;

internal static class OnQueryActivePlayerSanctionsCallbackInternalImplementation
{
	private static OnQueryActivePlayerSanctionsCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryActivePlayerSanctionsCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryActivePlayerSanctionsCallbackInternal))]
	public static void EntryPoint(ref QueryActivePlayerSanctionsCallbackInfoInternal data) { }

	public static OnQueryActivePlayerSanctionsCallbackInternal get_Delegate() { }

}

