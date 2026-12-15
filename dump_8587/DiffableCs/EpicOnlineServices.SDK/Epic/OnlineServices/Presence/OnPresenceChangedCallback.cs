namespace Epic.OnlineServices.Presence;

public sealed class OnPresenceChangedCallback : MulticastDelegate
{

	public OnPresenceChangedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref PresenceChangedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref PresenceChangedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref PresenceChangedCallbackInfo data) { }

}

