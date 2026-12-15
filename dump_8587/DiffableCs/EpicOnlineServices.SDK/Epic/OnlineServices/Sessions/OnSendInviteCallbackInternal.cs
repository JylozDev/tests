namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnSendInviteCallbackInternal : MulticastDelegate
{

	public OnSendInviteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SendInviteCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SendInviteCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref SendInviteCallbackInfoInternal data) { }

}

