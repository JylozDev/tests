namespace Epic.OnlineServices.AntiCheatServer;

public sealed class OnClientActionRequiredCallback : MulticastDelegate
{

	public OnClientActionRequiredCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnClientActionRequiredCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnClientActionRequiredCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref OnClientActionRequiredCallbackInfo data) { }

}

