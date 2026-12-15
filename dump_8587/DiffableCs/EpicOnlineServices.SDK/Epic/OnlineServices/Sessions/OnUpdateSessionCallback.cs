namespace Epic.OnlineServices.Sessions;

public sealed class OnUpdateSessionCallback : MulticastDelegate
{

	public OnUpdateSessionCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UpdateSessionCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UpdateSessionCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref UpdateSessionCallbackInfo data) { }

}

