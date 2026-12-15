namespace Epic.OnlineServices.Connect;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnVerifyIdTokenCallbackInternal : MulticastDelegate
{

	public OnVerifyIdTokenCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref VerifyIdTokenCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref VerifyIdTokenCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref VerifyIdTokenCallbackInfoInternal data) { }

}

