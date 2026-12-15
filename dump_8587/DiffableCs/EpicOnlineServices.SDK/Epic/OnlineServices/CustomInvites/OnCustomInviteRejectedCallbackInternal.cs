namespace Epic.OnlineServices.CustomInvites;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnCustomInviteRejectedCallbackInternal : MulticastDelegate
{

	public OnCustomInviteRejectedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref CustomInviteRejectedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref CustomInviteRejectedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref CustomInviteRejectedCallbackInfoInternal data) { }

}

