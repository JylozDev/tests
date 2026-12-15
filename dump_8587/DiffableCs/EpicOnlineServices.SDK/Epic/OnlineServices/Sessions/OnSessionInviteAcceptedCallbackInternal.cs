namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnSessionInviteAcceptedCallbackInternal : MulticastDelegate
{

	public OnSessionInviteAcceptedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SessionInviteAcceptedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SessionInviteAcceptedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref SessionInviteAcceptedCallbackInfoInternal data) { }

}

