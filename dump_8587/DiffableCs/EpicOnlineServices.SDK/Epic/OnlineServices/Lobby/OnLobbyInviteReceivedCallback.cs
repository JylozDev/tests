namespace Epic.OnlineServices.Lobby;

public sealed class OnLobbyInviteReceivedCallback : MulticastDelegate
{

	public OnLobbyInviteReceivedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LobbyInviteReceivedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LobbyInviteReceivedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref LobbyInviteReceivedCallbackInfo data) { }

}

