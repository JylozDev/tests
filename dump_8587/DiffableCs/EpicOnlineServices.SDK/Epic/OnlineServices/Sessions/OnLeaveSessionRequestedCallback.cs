namespace Epic.OnlineServices.Sessions;

public sealed class OnLeaveSessionRequestedCallback : MulticastDelegate
{

	public OnLeaveSessionRequestedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LeaveSessionRequestedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LeaveSessionRequestedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref LeaveSessionRequestedCallbackInfo data) { }

}

