namespace Epic.OnlineServices.RTCAudio;

internal static class OnQueryOutputDevicesInformationCallbackInternalImplementation
{
	private static OnQueryOutputDevicesInformationCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryOutputDevicesInformationCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryOutputDevicesInformationCallbackInternal))]
	public static void EntryPoint(ref OnQueryOutputDevicesInformationCallbackInfoInternal data) { }

	public static OnQueryOutputDevicesInformationCallbackInternal get_Delegate() { }

}

