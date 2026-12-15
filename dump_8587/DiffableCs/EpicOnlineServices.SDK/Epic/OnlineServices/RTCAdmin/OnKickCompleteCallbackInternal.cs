namespace Epic.OnlineServices.RTCAdmin;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnKickCompleteCallbackInternal : MulticastDelegate
{

	public OnKickCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref KickCompleteCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref KickCompleteCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref KickCompleteCallbackInfoInternal data) { }

}

