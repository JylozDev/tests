namespace Epic.OnlineServices.Sessions;

public sealed class OnSendInviteCallback : MulticastDelegate
{

	public OnSendInviteCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SendInviteCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SendInviteCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref SendInviteCallbackInfo data) { }

}

