namespace Epic.OnlineServices.Connect;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnCreateUserCallbackInternal : MulticastDelegate
{

	public OnCreateUserCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref CreateUserCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref CreateUserCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref CreateUserCallbackInfoInternal data) { }

}

