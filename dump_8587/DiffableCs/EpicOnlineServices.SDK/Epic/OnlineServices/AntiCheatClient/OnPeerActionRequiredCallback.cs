namespace Epic.OnlineServices.AntiCheatClient;

public sealed class OnPeerActionRequiredCallback : MulticastDelegate
{

	public OnPeerActionRequiredCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnClientActionRequiredCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnClientActionRequiredCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref OnClientActionRequiredCallbackInfo data) { }

}

