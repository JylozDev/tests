namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnKickMemberCallbackInternal : MulticastDelegate
{

	public OnKickMemberCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref KickMemberCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref KickMemberCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref KickMemberCallbackInfoInternal data) { }

}

