namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnRTCRoomConnectionChangedCallbackInternal : MulticastDelegate
{

	public OnRTCRoomConnectionChangedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref RTCRoomConnectionChangedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref RTCRoomConnectionChangedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref RTCRoomConnectionChangedCallbackInfoInternal data) { }

}

