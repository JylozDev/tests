namespace Epic.OnlineServices.IntegratedPlatform;

public sealed class OnUserLoginStatusChangedCallback : MulticastDelegate
{

	public OnUserLoginStatusChangedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UserLoginStatusChangedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UserLoginStatusChangedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref UserLoginStatusChangedCallbackInfo data) { }

}

