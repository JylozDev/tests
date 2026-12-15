namespace Epic.OnlineServices.RTCAdmin;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryJoinRoomTokenCompleteCallbackInternal : MulticastDelegate
{

	public OnQueryJoinRoomTokenCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryJoinRoomTokenCompleteCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryJoinRoomTokenCompleteCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryJoinRoomTokenCompleteCallbackInfoInternal data) { }

}

