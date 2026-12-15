namespace Epic.OnlineServices.AntiCheatServer;

public sealed class OnMessageToClientCallback : MulticastDelegate
{

	public OnMessageToClientCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnMessageToClientCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnMessageToClientCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref OnMessageToClientCallbackInfo data) { }

}

