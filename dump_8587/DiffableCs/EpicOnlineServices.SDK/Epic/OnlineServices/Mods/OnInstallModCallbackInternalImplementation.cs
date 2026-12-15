namespace Epic.OnlineServices.Mods;

internal static class OnInstallModCallbackInternalImplementation
{
	private static OnInstallModCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnInstallModCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnInstallModCallbackInternal))]
	public static void EntryPoint(ref InstallModCallbackInfoInternal data) { }

	public static OnInstallModCallbackInternal get_Delegate() { }

}

