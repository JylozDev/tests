namespace Epic.OnlineServices.Connect;

public sealed class OnLoginCallback : MulticastDelegate
{

	public OnLoginCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LoginCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LoginCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref LoginCallbackInfo data) { }

}

