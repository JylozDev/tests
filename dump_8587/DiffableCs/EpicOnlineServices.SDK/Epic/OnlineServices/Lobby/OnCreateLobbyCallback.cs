namespace Epic.OnlineServices.Lobby;

public sealed class OnCreateLobbyCallback : MulticastDelegate
{

	public OnCreateLobbyCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref CreateLobbyCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref CreateLobbyCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref CreateLobbyCallbackInfo data) { }

}

