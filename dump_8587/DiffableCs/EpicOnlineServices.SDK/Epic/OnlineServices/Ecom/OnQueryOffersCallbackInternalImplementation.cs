namespace Epic.OnlineServices.Ecom;

internal static class OnQueryOffersCallbackInternalImplementation
{
	private static OnQueryOffersCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnQueryOffersCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnQueryOffersCallbackInternal))]
	public static void EntryPoint(ref QueryOffersCallbackInfoInternal data) { }

	public static OnQueryOffersCallbackInternal get_Delegate() { }

}

