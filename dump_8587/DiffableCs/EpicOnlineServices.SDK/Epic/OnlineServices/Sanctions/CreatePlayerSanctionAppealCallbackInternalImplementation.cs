namespace Epic.OnlineServices.Sanctions;

internal static class CreatePlayerSanctionAppealCallbackInternalImplementation
{
	private static CreatePlayerSanctionAppealCallbackInternal s_Delegate; //Field offset: 0x0

	public static CreatePlayerSanctionAppealCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(CreatePlayerSanctionAppealCallbackInternal))]
	public static void EntryPoint(ref CreatePlayerSanctionAppealCallbackInfoInternal data) { }

	public static CreatePlayerSanctionAppealCallbackInternal get_Delegate() { }

}

