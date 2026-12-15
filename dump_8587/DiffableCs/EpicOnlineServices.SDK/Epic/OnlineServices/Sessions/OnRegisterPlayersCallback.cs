namespace Epic.OnlineServices.Sessions;

public sealed class OnRegisterPlayersCallback : MulticastDelegate
{

	public OnRegisterPlayersCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref RegisterPlayersCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref RegisterPlayersCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref RegisterPlayersCallbackInfo data) { }

}

