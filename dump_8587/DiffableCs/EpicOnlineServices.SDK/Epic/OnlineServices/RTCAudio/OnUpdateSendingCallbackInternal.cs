namespace Epic.OnlineServices.RTCAudio;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnUpdateSendingCallbackInternal : MulticastDelegate
{

	public OnUpdateSendingCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UpdateSendingCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UpdateSendingCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref UpdateSendingCallbackInfoInternal data) { }

}

