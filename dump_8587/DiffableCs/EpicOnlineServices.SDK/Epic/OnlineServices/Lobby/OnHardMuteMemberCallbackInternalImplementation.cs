namespace Epic.OnlineServices.Lobby;

internal static class OnHardMuteMemberCallbackInternalImplementation
{
	private static OnHardMuteMemberCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnHardMuteMemberCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnHardMuteMemberCallbackInternal))]
	public static void EntryPoint(ref HardMuteMemberCallbackInfoInternal data) { }

	public static OnHardMuteMemberCallbackInternal get_Delegate() { }

}

