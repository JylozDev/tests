namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnSessionInviteRejectedCallbackInternal : MulticastDelegate
{

	public OnSessionInviteRejectedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SessionInviteRejectedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SessionInviteRejectedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref SessionInviteRejectedCallbackInfoInternal data) { }

}

