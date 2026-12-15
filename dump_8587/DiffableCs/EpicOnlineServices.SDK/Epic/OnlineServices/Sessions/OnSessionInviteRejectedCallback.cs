namespace Epic.OnlineServices.Sessions;

public sealed class OnSessionInviteRejectedCallback : MulticastDelegate
{

	public OnSessionInviteRejectedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SessionInviteRejectedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SessionInviteRejectedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref SessionInviteRejectedCallbackInfo data) { }

}

