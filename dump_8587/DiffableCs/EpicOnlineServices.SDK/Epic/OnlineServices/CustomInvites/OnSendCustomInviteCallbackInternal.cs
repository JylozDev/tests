namespace Epic.OnlineServices.CustomInvites;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnSendCustomInviteCallbackInternal : MulticastDelegate
{

	public OnSendCustomInviteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SendCustomInviteCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SendCustomInviteCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref SendCustomInviteCallbackInfoInternal data) { }

}

