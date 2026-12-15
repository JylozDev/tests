namespace Epic.OnlineServices.Mods;

internal static class OnUninstallModCallbackInternalImplementation
{
	private static OnUninstallModCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnUninstallModCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnUninstallModCallbackInternal))]
	public static void EntryPoint(ref UninstallModCallbackInfoInternal data) { }

	public static OnUninstallModCallbackInternal get_Delegate() { }

}

