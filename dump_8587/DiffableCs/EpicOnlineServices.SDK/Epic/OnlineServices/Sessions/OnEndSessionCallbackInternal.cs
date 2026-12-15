namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnEndSessionCallbackInternal : MulticastDelegate
{

	public OnEndSessionCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref EndSessionCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref EndSessionCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref EndSessionCallbackInfoInternal data) { }

}

