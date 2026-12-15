namespace Epic.OnlineServices.Lobby;

public sealed class OnUpdateLobbyCallback : MulticastDelegate
{

	public OnUpdateLobbyCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UpdateLobbyCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UpdateLobbyCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref UpdateLobbyCallbackInfo data) { }

}

