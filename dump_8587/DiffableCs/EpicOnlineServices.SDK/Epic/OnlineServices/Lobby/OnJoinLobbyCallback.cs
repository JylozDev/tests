namespace Epic.OnlineServices.Lobby;

public sealed class OnJoinLobbyCallback : MulticastDelegate
{

	public OnJoinLobbyCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref JoinLobbyCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref JoinLobbyCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref JoinLobbyCallbackInfo data) { }

}

