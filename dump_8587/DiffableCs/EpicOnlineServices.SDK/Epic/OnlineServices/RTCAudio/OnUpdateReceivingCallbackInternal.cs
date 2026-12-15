namespace Epic.OnlineServices.RTCAudio;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnUpdateReceivingCallbackInternal : MulticastDelegate
{

	public OnUpdateReceivingCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UpdateReceivingCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UpdateReceivingCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref UpdateReceivingCallbackInfoInternal data) { }

}

