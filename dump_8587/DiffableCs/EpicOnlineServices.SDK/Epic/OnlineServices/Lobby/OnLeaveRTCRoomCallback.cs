namespace Epic.OnlineServices.Lobby;

public sealed class OnLeaveRTCRoomCallback : MulticastDelegate
{

	public OnLeaveRTCRoomCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LeaveRTCRoomCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LeaveRTCRoomCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref LeaveRTCRoomCallbackInfo data) { }

}

