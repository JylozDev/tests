namespace Epic.OnlineServices.Connect;

public sealed class OnLogoutCallback : MulticastDelegate
{

	public OnLogoutCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LogoutCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LogoutCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref LogoutCallbackInfo data) { }

}

