namespace Epic.OnlineServices.Logging;

internal static class LogMessageFuncInternalImplementation
{
	private static LogMessageFuncInternal s_Delegate; //Field offset: 0x0

	public static LogMessageFuncInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(LogMessageFuncInternal))]
	public static void EntryPoint(ref LogMessageInternal message) { }

	public static LogMessageFuncInternal get_Delegate() { }

}

