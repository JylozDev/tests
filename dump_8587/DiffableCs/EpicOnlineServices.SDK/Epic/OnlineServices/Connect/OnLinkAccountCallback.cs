namespace Epic.OnlineServices.Connect;

public sealed class OnLinkAccountCallback : MulticastDelegate
{

	public OnLinkAccountCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LinkAccountCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LinkAccountCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref LinkAccountCallbackInfo data) { }

}

