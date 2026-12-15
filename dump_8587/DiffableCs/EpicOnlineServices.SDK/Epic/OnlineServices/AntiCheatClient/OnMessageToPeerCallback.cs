namespace Epic.OnlineServices.AntiCheatClient;

public sealed class OnMessageToPeerCallback : MulticastDelegate
{

	public OnMessageToPeerCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnMessageToClientCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnMessageToClientCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref OnMessageToClientCallbackInfo data) { }

}

