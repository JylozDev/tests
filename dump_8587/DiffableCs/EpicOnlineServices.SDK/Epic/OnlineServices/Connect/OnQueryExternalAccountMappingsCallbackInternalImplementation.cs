namespace Epic.OnlineServices.Connect;

internal static class OnQueryExternalAccountMappingsCallbackInternalImplementation
{
	private static OnQueryExternalAccountMappingsCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryExternalAccountMappingsCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryExternalAccountMappingsCallbackInternal))]
	public static void EntryPoint(ref QueryExternalAccountMappingsCallbackInfoInternal data) { }

	public static OnQueryExternalAccountMappingsCallbackInternal get_Delegate() { }

}

