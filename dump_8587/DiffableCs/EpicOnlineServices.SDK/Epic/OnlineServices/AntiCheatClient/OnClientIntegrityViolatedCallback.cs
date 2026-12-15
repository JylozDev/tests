namespace Epic.OnlineServices.AntiCheatClient;

public sealed class OnClientIntegrityViolatedCallback : MulticastDelegate
{

	public OnClientIntegrityViolatedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnClientIntegrityViolatedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnClientIntegrityViolatedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref OnClientIntegrityViolatedCallbackInfo data) { }

}

