namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnLobbyInviteReceivedCallbackInternal : MulticastDelegate
{

	public OnLobbyInviteReceivedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LobbyInviteReceivedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LobbyInviteReceivedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref LobbyInviteReceivedCallbackInfoInternal data) { }

}

