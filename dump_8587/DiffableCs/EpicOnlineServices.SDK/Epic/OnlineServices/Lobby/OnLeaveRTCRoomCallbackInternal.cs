namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnLeaveRTCRoomCallbackInternal : MulticastDelegate
{

	public OnLeaveRTCRoomCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LeaveRTCRoomCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LeaveRTCRoomCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref LeaveRTCRoomCallbackInfoInternal data) { }

}

