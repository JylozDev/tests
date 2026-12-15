namespace Epic.OnlineServices.Presence;

public sealed class SetPresenceCompleteCallback : MulticastDelegate
{

	public SetPresenceCompleteCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SetPresenceCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SetPresenceCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref SetPresenceCallbackInfo data) { }

}

