namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnJoinRTCRoomCallbackInternal : MulticastDelegate
{

	public OnJoinRTCRoomCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref JoinRTCRoomCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref JoinRTCRoomCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref JoinRTCRoomCallbackInfoInternal data) { }

}

