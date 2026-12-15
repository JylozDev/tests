namespace Epic.OnlineServices.Connect;

internal static class OnTransferDeviceIdAccountCallbackInternalImplementation
{
	private static OnTransferDeviceIdAccountCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnTransferDeviceIdAccountCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnTransferDeviceIdAccountCallbackInternal))]
	public static void EntryPoint(ref TransferDeviceIdAccountCallbackInfoInternal data) { }

	public static OnTransferDeviceIdAccountCallbackInternal get_Delegate() { }

}

