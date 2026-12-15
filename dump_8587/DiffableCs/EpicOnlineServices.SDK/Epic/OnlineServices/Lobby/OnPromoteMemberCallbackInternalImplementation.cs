namespace Epic.OnlineServices.Lobby;

internal static class OnPromoteMemberCallbackInternalImplementation
{
	private static OnPromoteMemberCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnPromoteMemberCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnPromoteMemberCallbackInternal))]
	public static void EntryPoint(ref PromoteMemberCallbackInfoInternal data) { }

	public static OnPromoteMemberCallbackInternal get_Delegate() { }

}

