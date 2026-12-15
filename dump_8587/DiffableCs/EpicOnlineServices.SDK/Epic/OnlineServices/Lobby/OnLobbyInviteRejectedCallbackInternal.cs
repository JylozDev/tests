namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnLobbyInviteRejectedCallbackInternal : MulticastDelegate
{

	public OnLobbyInviteRejectedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LobbyInviteRejectedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LobbyInviteRejectedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref LobbyInviteRejectedCallbackInfoInternal data) { }

}

