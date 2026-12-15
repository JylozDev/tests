namespace Epic.OnlineServices.P2P;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnPeerConnectionEstablishedCallbackInternal : MulticastDelegate
{

	public OnPeerConnectionEstablishedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnPeerConnectionEstablishedInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnPeerConnectionEstablishedInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnPeerConnectionEstablishedInfoInternal data) { }

}

