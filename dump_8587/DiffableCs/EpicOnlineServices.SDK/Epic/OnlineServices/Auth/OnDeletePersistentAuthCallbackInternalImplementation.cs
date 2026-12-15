namespace Epic.OnlineServices.Auth;

internal static class OnDeletePersistentAuthCallbackInternalImplementation
{
	private static OnDeletePersistentAuthCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnDeletePersistentAuthCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnDeletePersistentAuthCallbackInternal))]
	public static void EntryPoint(ref DeletePersistentAuthCallbackInfoInternal data) { }

	public static OnDeletePersistentAuthCallbackInternal get_Delegate() { }

}

