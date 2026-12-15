namespace Epic.OnlineServices.UserInfo;

public sealed class OnQueryUserInfoCallback : MulticastDelegate
{

	public OnQueryUserInfoCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryUserInfoCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryUserInfoCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref QueryUserInfoCallbackInfo data) { }

}

