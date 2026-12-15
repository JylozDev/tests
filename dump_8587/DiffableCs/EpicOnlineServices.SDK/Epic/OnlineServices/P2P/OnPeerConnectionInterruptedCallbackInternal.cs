namespace Epic.OnlineServices.P2P;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnPeerConnectionInterruptedCallbackInternal : MulticastDelegate
{

	public OnPeerConnectionInterruptedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnPeerConnectionInterruptedInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnPeerConnectionInterruptedInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnPeerConnectionInterruptedInfoInternal data) { }

}

