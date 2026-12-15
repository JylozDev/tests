namespace Epic.OnlineServices.Sessions;

public sealed class OnUnregisterPlayersCallback : MulticastDelegate
{

	public OnUnregisterPlayersCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UnregisterPlayersCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UnregisterPlayersCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref UnregisterPlayersCallbackInfo data) { }

}

