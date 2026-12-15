namespace Epic.OnlineServices.Connect;

public sealed class OnAuthExpirationCallback : MulticastDelegate
{

	public OnAuthExpirationCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref AuthExpirationCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref AuthExpirationCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref AuthExpirationCallbackInfo data) { }

}

