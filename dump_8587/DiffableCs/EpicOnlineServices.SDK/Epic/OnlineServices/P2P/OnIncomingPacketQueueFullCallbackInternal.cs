namespace Epic.OnlineServices.P2P;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnIncomingPacketQueueFullCallbackInternal : MulticastDelegate
{

	public OnIncomingPacketQueueFullCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnIncomingPacketQueueFullInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnIncomingPacketQueueFullInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnIncomingPacketQueueFullInfoInternal data) { }

}

