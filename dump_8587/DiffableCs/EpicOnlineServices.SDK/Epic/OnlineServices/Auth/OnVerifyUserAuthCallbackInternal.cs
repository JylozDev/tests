namespace Epic.OnlineServices.Auth;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnVerifyUserAuthCallbackInternal : MulticastDelegate
{

	public OnVerifyUserAuthCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref VerifyUserAuthCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref VerifyUserAuthCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref VerifyUserAuthCallbackInfoInternal data) { }

}

