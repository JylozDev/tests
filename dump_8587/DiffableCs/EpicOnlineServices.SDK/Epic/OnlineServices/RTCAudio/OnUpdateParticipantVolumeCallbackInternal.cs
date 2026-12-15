namespace Epic.OnlineServices.RTCAudio;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnUpdateParticipantVolumeCallbackInternal : MulticastDelegate
{

	public OnUpdateParticipantVolumeCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UpdateParticipantVolumeCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UpdateParticipantVolumeCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref UpdateParticipantVolumeCallbackInfoInternal data) { }

}

