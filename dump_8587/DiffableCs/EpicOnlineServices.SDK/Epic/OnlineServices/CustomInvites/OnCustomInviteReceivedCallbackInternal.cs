namespace Epic.OnlineServices.CustomInvites;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnCustomInviteReceivedCallbackInternal : MulticastDelegate
{

	public OnCustomInviteReceivedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnCustomInviteReceivedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnCustomInviteReceivedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnCustomInviteReceivedCallbackInfoInternal data) { }

}

