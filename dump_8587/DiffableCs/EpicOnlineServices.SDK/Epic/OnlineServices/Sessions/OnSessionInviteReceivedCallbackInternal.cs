namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnSessionInviteReceivedCallbackInternal : MulticastDelegate
{

	public OnSessionInviteReceivedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SessionInviteReceivedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SessionInviteReceivedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref SessionInviteReceivedCallbackInfoInternal data) { }

}

