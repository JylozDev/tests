namespace Epic.OnlineServices.Sessions;

internal static class SessionSearchOnFindCallbackInternalImplementation
{
	private static SessionSearchOnFindCallbackInternal s_Delegate; //Field offset: 0x0

	public static SessionSearchOnFindCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(SessionSearchOnFindCallbackInternal))]
	public static void EntryPoint(ref SessionSearchFindCallbackInfoInternal data) { }

	public static SessionSearchOnFindCallbackInternal get_Delegate() { }

}

