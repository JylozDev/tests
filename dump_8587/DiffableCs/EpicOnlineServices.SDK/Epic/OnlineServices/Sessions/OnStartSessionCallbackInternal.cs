namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnStartSessionCallbackInternal : MulticastDelegate
{

	public OnStartSessionCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref StartSessionCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref StartSessionCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref StartSessionCallbackInfoInternal data) { }

}

