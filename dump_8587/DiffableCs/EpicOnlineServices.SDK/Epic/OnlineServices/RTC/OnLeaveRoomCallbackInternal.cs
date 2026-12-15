namespace Epic.OnlineServices.RTC;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnLeaveRoomCallbackInternal : MulticastDelegate
{

	public OnLeaveRoomCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LeaveRoomCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LeaveRoomCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref LeaveRoomCallbackInfoInternal data) { }

}

