namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnRejectInviteCallbackInternal : MulticastDelegate
{

	public OnRejectInviteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref RejectInviteCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref RejectInviteCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref RejectInviteCallbackInfoInternal data) { }

}

