namespace Epic.OnlineServices.Sessions;

public sealed class OnEndSessionCallback : MulticastDelegate
{

	public OnEndSessionCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref EndSessionCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref EndSessionCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref EndSessionCallbackInfo data) { }

}

