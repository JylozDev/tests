namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnUpdateSessionCallbackInternal : MulticastDelegate
{

	public OnUpdateSessionCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UpdateSessionCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UpdateSessionCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref UpdateSessionCallbackInfoInternal data) { }

}

