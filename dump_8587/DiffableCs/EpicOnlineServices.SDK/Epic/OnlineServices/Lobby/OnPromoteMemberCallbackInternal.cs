namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnPromoteMemberCallbackInternal : MulticastDelegate
{

	public OnPromoteMemberCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref PromoteMemberCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref PromoteMemberCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref PromoteMemberCallbackInfoInternal data) { }

}

