namespace Epic.OnlineServices.P2P;

internal static class OnIncomingPacketQueueFullCallbackInternalImplementation
{
	private static OnIncomingPacketQueueFullCallbackInternal s_Delegate; //Field offset: 0x0

	public static OnIncomingPacketQueueFullCallbackInternal Delegate
	{
		 get { } //Length: 327
	}

	[MonoPInvokeCallback(typeof(OnIncomingPacketQueueFullCallbackInternal))]
	public static void EntryPoint(ref OnIncomingPacketQueueFullInfoInternal data) { }

	public static OnIncomingPacketQueueFullCallbackInternal get_Delegate() { }

}

