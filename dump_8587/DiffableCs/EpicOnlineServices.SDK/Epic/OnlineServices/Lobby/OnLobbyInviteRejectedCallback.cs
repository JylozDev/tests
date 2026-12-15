namespace Epic.OnlineServices.Lobby;

public sealed class OnLobbyInviteRejectedCallback : MulticastDelegate
{

	public OnLobbyInviteRejectedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LobbyInviteRejectedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LobbyInviteRejectedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref LobbyInviteRejectedCallbackInfo data) { }

}

