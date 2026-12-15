namespace Epic.OnlineServices.RTC;

public sealed class OnJoinRoomCallback : MulticastDelegate
{

	public OnJoinRoomCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref JoinRoomCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref JoinRoomCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref JoinRoomCallbackInfo data) { }

}

