namespace Epic.OnlineServices.Friends;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnAcceptInviteCallbackInternal : MulticastDelegate
{

	public OnAcceptInviteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref AcceptInviteCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref AcceptInviteCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref AcceptInviteCallbackInfoInternal data) { }

}

