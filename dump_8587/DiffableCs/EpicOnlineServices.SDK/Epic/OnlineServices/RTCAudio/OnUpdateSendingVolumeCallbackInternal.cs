namespace Epic.OnlineServices.RTCAudio;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnUpdateSendingVolumeCallbackInternal : MulticastDelegate
{

	public OnUpdateSendingVolumeCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UpdateSendingVolumeCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UpdateSendingVolumeCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref UpdateSendingVolumeCallbackInfoInternal data) { }

}

