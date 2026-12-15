namespace Epic.OnlineServices.Lobby;

public sealed class OnLeaveLobbyCallback : MulticastDelegate
{

	public OnLeaveLobbyCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LeaveLobbyCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LeaveLobbyCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref LeaveLobbyCallbackInfo data) { }

}

