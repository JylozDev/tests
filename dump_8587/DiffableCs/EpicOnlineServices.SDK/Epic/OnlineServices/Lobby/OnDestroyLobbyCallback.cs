namespace Epic.OnlineServices.Lobby;

public sealed class OnDestroyLobbyCallback : MulticastDelegate
{

	public OnDestroyLobbyCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref DestroyLobbyCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref DestroyLobbyCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref DestroyLobbyCallbackInfo data) { }

}

