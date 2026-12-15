namespace Epic.OnlineServices.Ecom;

internal static class OnCheckoutCallbackInternalImplementation
{
	private static OnCheckoutCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnCheckoutCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnCheckoutCallbackInternal))]
	public static void EntryPoint(ref CheckoutCallbackInfoInternal data) { }

	public static OnCheckoutCallbackInternal get_Delegate() { }

}

