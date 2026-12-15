namespace Epic.OnlineServices.Mods;

internal static class OnEnumerateModsCallbackInternalImplementation
{
	private static OnEnumerateModsCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnEnumerateModsCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnEnumerateModsCallbackInternal))]
	public static void EntryPoint(ref EnumerateModsCallbackInfoInternal data) { }

	public static OnEnumerateModsCallbackInternal get_Delegate() { }

}

