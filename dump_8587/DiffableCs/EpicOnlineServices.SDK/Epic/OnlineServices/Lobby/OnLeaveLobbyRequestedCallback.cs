namespace Epic.OnlineServices.Lobby;

public sealed class OnLeaveLobbyRequestedCallback : MulticastDelegate
{

	public OnLeaveLobbyRequestedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LeaveLobbyRequestedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LeaveLobbyRequestedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref LeaveLobbyRequestedCallbackInfo data) { }

}

