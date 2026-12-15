namespace Epic.OnlineServices.Auth;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnCancelLoginCallbackInternal : MulticastDelegate
{

	public OnCancelLoginCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref CancelLoginCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref CancelLoginCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref CancelLoginCallbackInfoInternal data) { }

}

