namespace Epic.OnlineServices.Auth;

public sealed class OnVerifyUserAuthCallback : MulticastDelegate
{

	public OnVerifyUserAuthCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref VerifyUserAuthCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref VerifyUserAuthCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref VerifyUserAuthCallbackInfo data) { }

}

