namespace Epic.OnlineServices.Connect;

internal static class OnQueryProductUserIdMappingsCallbackInternalImplementation
{
	private static OnQueryProductUserIdMappingsCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryProductUserIdMappingsCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryProductUserIdMappingsCallbackInternal))]
	public static void EntryPoint(ref QueryProductUserIdMappingsCallbackInfoInternal data) { }

	public static OnQueryProductUserIdMappingsCallbackInternal get_Delegate() { }

}

