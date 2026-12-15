namespace Epic.OnlineServices.Sessions;

public sealed class OnJoinSessionCallback : MulticastDelegate
{

	public OnJoinSessionCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref JoinSessionCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref JoinSessionCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref JoinSessionCallbackInfo data) { }

}

