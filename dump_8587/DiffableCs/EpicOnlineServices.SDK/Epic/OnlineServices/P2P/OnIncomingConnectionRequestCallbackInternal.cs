namespace Epic.OnlineServices.P2P;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnIncomingConnectionRequestCallbackInternal : MulticastDelegate
{

	public OnIncomingConnectionRequestCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnIncomingConnectionRequestInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnIncomingConnectionRequestInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnIncomingConnectionRequestInfoInternal data) { }

}

