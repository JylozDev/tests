namespace Epic.OnlineServices.Auth;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnDeletePersistentAuthCallbackInternal : MulticastDelegate
{

	public OnDeletePersistentAuthCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref DeletePersistentAuthCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref DeletePersistentAuthCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref DeletePersistentAuthCallbackInfoInternal data) { }

}

