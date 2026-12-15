namespace Epic.OnlineServices.RTCAudio;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnUpdateReceivingVolumeCallbackInternal : MulticastDelegate
{

	public OnUpdateReceivingVolumeCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UpdateReceivingVolumeCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UpdateReceivingVolumeCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref UpdateReceivingVolumeCallbackInfoInternal data) { }

}

