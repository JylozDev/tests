namespace Epic.OnlineServices.Lobby;

public sealed class OnLobbyMemberStatusReceivedCallback : MulticastDelegate
{

	public OnLobbyMemberStatusReceivedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LobbyMemberStatusReceivedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LobbyMemberStatusReceivedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref LobbyMemberStatusReceivedCallbackInfo data) { }

}

