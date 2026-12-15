namespace Epic.OnlineServices.RTC;

public sealed class OnDisconnectedCallback : MulticastDelegate
{

	public OnDisconnectedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref DisconnectedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref DisconnectedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref DisconnectedCallbackInfo data) { }

}

