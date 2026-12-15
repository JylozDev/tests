namespace Epic.OnlineServices.Connect;

public sealed class OnLoginStatusChangedCallback : MulticastDelegate
{

	public OnLoginStatusChangedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LoginStatusChangedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LoginStatusChangedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref LoginStatusChangedCallbackInfo data) { }

}

