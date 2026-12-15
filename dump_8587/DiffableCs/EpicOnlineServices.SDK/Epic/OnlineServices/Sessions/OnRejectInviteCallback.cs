namespace Epic.OnlineServices.Sessions;

public sealed class OnRejectInviteCallback : MulticastDelegate
{

	public OnRejectInviteCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref RejectInviteCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref RejectInviteCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref RejectInviteCallbackInfo data) { }

}

