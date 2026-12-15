namespace Epic.OnlineServices.Lobby;

internal static class OnKickMemberCallbackInternalImplementation
{
	private static OnKickMemberCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnKickMemberCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnKickMemberCallbackInternal))]
	public static void EntryPoint(ref KickMemberCallbackInfoInternal data) { }

	public static OnKickMemberCallbackInternal get_Delegate() { }

}

