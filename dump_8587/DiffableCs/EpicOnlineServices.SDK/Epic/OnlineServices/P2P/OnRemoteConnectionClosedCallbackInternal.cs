namespace Epic.OnlineServices.P2P;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnRemoteConnectionClosedCallbackInternal : MulticastDelegate
{

	public OnRemoteConnectionClosedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnRemoteConnectionClosedInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnRemoteConnectionClosedInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnRemoteConnectionClosedInfoInternal data) { }

}

