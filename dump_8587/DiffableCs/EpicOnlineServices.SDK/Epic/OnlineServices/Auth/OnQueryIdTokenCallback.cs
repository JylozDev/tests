namespace Epic.OnlineServices.Auth;

public sealed class OnQueryIdTokenCallback : MulticastDelegate
{

	public OnQueryIdTokenCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryIdTokenCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryIdTokenCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref QueryIdTokenCallbackInfo data) { }

}

