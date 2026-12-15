namespace Epic.OnlineServices.Connect;

public sealed class OnUnlinkAccountCallback : MulticastDelegate
{

	public OnUnlinkAccountCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UnlinkAccountCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UnlinkAccountCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref UnlinkAccountCallbackInfo data) { }

}

