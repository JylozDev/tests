namespace Epic.OnlineServices.P2P;

public sealed class OnIncomingPacketQueueFullCallback : MulticastDelegate
{

	public OnIncomingPacketQueueFullCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnIncomingPacketQueueFullInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnIncomingPacketQueueFullInfo data, IAsyncResult result) { }

	public override void Invoke(ref OnIncomingPacketQueueFullInfo data) { }

}

