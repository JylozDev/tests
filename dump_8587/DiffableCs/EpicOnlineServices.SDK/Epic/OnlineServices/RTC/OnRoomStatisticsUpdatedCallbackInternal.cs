namespace Epic.OnlineServices.RTC;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnRoomStatisticsUpdatedCallbackInternal : MulticastDelegate
{

	public OnRoomStatisticsUpdatedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref RoomStatisticsUpdatedInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref RoomStatisticsUpdatedInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref RoomStatisticsUpdatedInfoInternal data) { }

}

