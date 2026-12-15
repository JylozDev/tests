namespace Epic.OnlineServices.Ecom;

internal static class OnRedeemEntitlementsCallbackInternalImplementation
{
	private static OnRedeemEntitlementsCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnRedeemEntitlementsCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnRedeemEntitlementsCallbackInternal))]
	public static void EntryPoint(ref RedeemEntitlementsCallbackInfoInternal data) { }

	public static OnRedeemEntitlementsCallbackInternal get_Delegate() { }

}

