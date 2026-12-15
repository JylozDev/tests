namespace Epic.OnlineServices.Sessions;

public sealed class OnStartSessionCallback : MulticastDelegate
{

	public OnStartSessionCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref StartSessionCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref StartSessionCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref StartSessionCallbackInfo data) { }

}

