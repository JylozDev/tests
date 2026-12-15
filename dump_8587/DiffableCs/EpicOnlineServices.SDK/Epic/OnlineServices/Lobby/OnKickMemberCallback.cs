namespace Epic.OnlineServices.Lobby;

public sealed class OnKickMemberCallback : MulticastDelegate
{

	public OnKickMemberCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref KickMemberCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref KickMemberCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref KickMemberCallbackInfo data) { }

}

