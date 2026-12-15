namespace Epic.OnlineServices.RTC;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnJoinRoomCallbackInternal : MulticastDelegate
{

	public OnJoinRoomCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref JoinRoomCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref JoinRoomCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref JoinRoomCallbackInfoInternal data) { }

}

