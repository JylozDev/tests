namespace Epic.OnlineServices.AntiCheatClient;

public sealed class OnPeerAuthStatusChangedCallback : MulticastDelegate
{

	public OnPeerAuthStatusChangedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnClientAuthStatusChangedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnClientAuthStatusChangedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref OnClientAuthStatusChangedCallbackInfo data) { }

}

