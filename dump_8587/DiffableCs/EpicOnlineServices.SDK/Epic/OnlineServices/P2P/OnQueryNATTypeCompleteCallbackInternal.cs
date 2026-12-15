namespace Epic.OnlineServices.P2P;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryNATTypeCompleteCallbackInternal : MulticastDelegate
{

	public OnQueryNATTypeCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnQueryNATTypeCompleteInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnQueryNATTypeCompleteInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnQueryNATTypeCompleteInfoInternal data) { }

}

