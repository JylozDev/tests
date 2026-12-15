namespace Epic.OnlineServices.Lobby;

public sealed class OnLobbyMemberUpdateReceivedCallback : MulticastDelegate
{

	public OnLobbyMemberUpdateReceivedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LobbyMemberUpdateReceivedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LobbyMemberUpdateReceivedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref LobbyMemberUpdateReceivedCallbackInfo data) { }

}

