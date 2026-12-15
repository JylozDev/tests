namespace Epic.OnlineServices.Sessions;

public sealed class OnSessionInviteReceivedCallback : MulticastDelegate
{

	public OnSessionInviteReceivedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SessionInviteReceivedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SessionInviteReceivedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref SessionInviteReceivedCallbackInfo data) { }

}

