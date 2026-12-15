namespace Epic.OnlineServices.Connect;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnAuthExpirationCallbackInternal : MulticastDelegate
{

	public OnAuthExpirationCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref AuthExpirationCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref AuthExpirationCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref AuthExpirationCallbackInfoInternal data) { }

}

