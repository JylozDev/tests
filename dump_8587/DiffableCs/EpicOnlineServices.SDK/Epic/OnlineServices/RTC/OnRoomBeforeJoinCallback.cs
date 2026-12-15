namespace Epic.OnlineServices.RTC;

public sealed class OnRoomBeforeJoinCallback : MulticastDelegate
{

	public OnRoomBeforeJoinCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref RoomBeforeJoinCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref RoomBeforeJoinCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref RoomBeforeJoinCallbackInfo data) { }

}

