namespace Epic.OnlineServices.Ecom;

internal static class OnQueryEntitlementTokenCallbackInternalImplementation
{
	private static OnQueryEntitlementTokenCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryEntitlementTokenCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryEntitlementTokenCallbackInternal))]
	public static void EntryPoint(ref QueryEntitlementTokenCallbackInfoInternal data) { }

	public static OnQueryEntitlementTokenCallbackInternal get_Delegate() { }

}

