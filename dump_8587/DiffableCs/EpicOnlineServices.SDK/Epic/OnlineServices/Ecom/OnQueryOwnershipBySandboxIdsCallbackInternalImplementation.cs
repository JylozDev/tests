namespace Epic.OnlineServices.Ecom;

internal static class OnQueryOwnershipBySandboxIdsCallbackInternalImplementation
{
	private static OnQueryOwnershipBySandboxIdsCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryOwnershipBySandboxIdsCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryOwnershipBySandboxIdsCallbackInternal))]
	public static void EntryPoint(ref QueryOwnershipBySandboxIdsCallbackInfoInternal data) { }

	public static OnQueryOwnershipBySandboxIdsCallbackInternal get_Delegate() { }

}

