namespace Epic.OnlineServices.RTC;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnRoomBeforeJoinCallbackInternal : MulticastDelegate
{

	public OnRoomBeforeJoinCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref RoomBeforeJoinCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref RoomBeforeJoinCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref RoomBeforeJoinCallbackInfoInternal data) { }

}

