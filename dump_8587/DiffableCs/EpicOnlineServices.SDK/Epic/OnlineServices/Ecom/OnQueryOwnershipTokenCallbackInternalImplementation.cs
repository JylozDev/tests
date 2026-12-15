namespace Epic.OnlineServices.Ecom;

internal static class OnQueryOwnershipTokenCallbackInternalImplementation
{
	private static OnQueryOwnershipTokenCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryOwnershipTokenCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryOwnershipTokenCallbackInternal))]
	public static void EntryPoint(ref QueryOwnershipTokenCallbackInfoInternal data) { }

	public static OnQueryOwnershipTokenCallbackInternal get_Delegate() { }

}

