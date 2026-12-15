namespace Epic.OnlineServices.Lobby;

public sealed class OnLobbyUpdateReceivedCallback : MulticastDelegate
{

	public OnLobbyUpdateReceivedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LobbyUpdateReceivedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LobbyUpdateReceivedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref LobbyUpdateReceivedCallbackInfo data) { }

}

