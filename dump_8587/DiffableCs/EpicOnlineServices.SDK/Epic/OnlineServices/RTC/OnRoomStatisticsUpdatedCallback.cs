namespace Epic.OnlineServices.RTC;

public sealed class OnRoomStatisticsUpdatedCallback : MulticastDelegate
{

	public OnRoomStatisticsUpdatedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref RoomStatisticsUpdatedInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref RoomStatisticsUpdatedInfo data, IAsyncResult result) { }

	public override void Invoke(ref RoomStatisticsUpdatedInfo data) { }

}

