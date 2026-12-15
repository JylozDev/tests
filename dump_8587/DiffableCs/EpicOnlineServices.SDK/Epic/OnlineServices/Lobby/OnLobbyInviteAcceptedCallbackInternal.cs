namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnLobbyInviteAcceptedCallbackInternal : MulticastDelegate
{

	public OnLobbyInviteAcceptedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LobbyInviteAcceptedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LobbyInviteAcceptedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref LobbyInviteAcceptedCallbackInfoInternal data) { }

}

