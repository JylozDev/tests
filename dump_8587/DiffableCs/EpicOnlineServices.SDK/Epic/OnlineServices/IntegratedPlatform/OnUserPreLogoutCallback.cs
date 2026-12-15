namespace Epic.OnlineServices.IntegratedPlatform;

public sealed class OnUserPreLogoutCallback : MulticastDelegate
{

	public OnUserPreLogoutCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UserPreLogoutCallbackInfo data, AsyncCallback callback, object object) { }

	public override IntegratedPlatformPreLogoutAction EndInvoke(ref UserPreLogoutCallbackInfo data, IAsyncResult result) { }

	public override IntegratedPlatformPreLogoutAction Invoke(ref UserPreLogoutCallbackInfo data) { }

}

