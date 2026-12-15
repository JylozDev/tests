namespace Epic.OnlineServices.RTCAudio;

internal static class OnQueryInputDevicesInformationCallbackInternalImplementation
{
	private static OnQueryInputDevicesInformationCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryInputDevicesInformationCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryInputDevicesInformationCallbackInternal))]
	public static void EntryPoint(ref OnQueryInputDevicesInformationCallbackInfoInternal data) { }

	public static OnQueryInputDevicesInformationCallbackInternal get_Delegate() { }

}

