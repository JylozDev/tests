namespace Epic.OnlineServices.CustomInvites;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnSendCustomNativeInviteRequestedCallbackInternal : MulticastDelegate
{

	public OnSendCustomNativeInviteRequestedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SendCustomNativeInviteRequestedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SendCustomNativeInviteRequestedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref SendCustomNativeInviteRequestedCallbackInfoInternal data) { }

}

