namespace Epic.OnlineServices.Presence;

public sealed class OnQueryPresenceCompleteCallback : MulticastDelegate
{

	public OnQueryPresenceCompleteCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryPresenceCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryPresenceCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref QueryPresenceCallbackInfo data) { }

}

