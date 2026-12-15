namespace Epic.OnlineServices.RTC;

public sealed class OnLeaveRoomCallback : MulticastDelegate
{

	public OnLeaveRoomCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LeaveRoomCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LeaveRoomCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref LeaveRoomCallbackInfo data) { }

}

