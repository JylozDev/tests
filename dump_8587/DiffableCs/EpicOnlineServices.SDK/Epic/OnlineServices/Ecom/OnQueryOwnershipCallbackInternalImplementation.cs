namespace Epic.OnlineServices.Ecom;

internal static class OnQueryOwnershipCallbackInternalImplementation
{
	private static OnQueryOwnershipCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryOwnershipCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryOwnershipCallbackInternal))]
	public static void EntryPoint(ref QueryOwnershipCallbackInfoInternal data) { }

	public static OnQueryOwnershipCallbackInternal get_Delegate() { }

}

