namespace Epic.OnlineServices.Sessions;

public sealed class OnJoinSessionAcceptedCallback : MulticastDelegate
{

	public OnJoinSessionAcceptedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref JoinSessionAcceptedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref JoinSessionAcceptedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref JoinSessionAcceptedCallbackInfo data) { }

}

