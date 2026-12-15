namespace Epic.OnlineServices.Auth;

public sealed class OnCancelLoginCallback : MulticastDelegate
{

	public OnCancelLoginCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref CancelLoginCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref CancelLoginCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref CancelLoginCallbackInfo data) { }

}

