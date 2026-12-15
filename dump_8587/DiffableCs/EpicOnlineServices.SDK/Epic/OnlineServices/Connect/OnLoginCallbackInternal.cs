namespace Epic.OnlineServices.Connect;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnLoginCallbackInternal : MulticastDelegate
{

	public OnLoginCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LoginCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LoginCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref LoginCallbackInfoInternal data) { }

}

