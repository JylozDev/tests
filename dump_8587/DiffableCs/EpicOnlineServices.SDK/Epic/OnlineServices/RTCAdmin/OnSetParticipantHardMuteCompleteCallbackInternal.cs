namespace Epic.OnlineServices.RTCAdmin;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnSetParticipantHardMuteCompleteCallbackInternal : MulticastDelegate
{

	public OnSetParticipantHardMuteCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SetParticipantHardMuteCompleteCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SetParticipantHardMuteCompleteCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref SetParticipantHardMuteCompleteCallbackInfoInternal data) { }

}

