namespace Epic.OnlineServices.CustomInvites;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnCustomInviteAcceptedCallbackInternal : MulticastDelegate
{

	public OnCustomInviteAcceptedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnCustomInviteAcceptedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnCustomInviteAcceptedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnCustomInviteAcceptedCallbackInfoInternal data) { }

}

