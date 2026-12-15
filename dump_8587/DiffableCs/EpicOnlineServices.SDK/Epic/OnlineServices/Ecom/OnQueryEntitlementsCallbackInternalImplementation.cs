namespace Epic.OnlineServices.Ecom;

internal static class OnQueryEntitlementsCallbackInternalImplementation
{
	private static OnQueryEntitlementsCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryEntitlementsCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryEntitlementsCallbackInternal))]
	public static void EntryPoint(ref QueryEntitlementsCallbackInfoInternal data) { }

	public static OnQueryEntitlementsCallbackInternal get_Delegate() { }

}

