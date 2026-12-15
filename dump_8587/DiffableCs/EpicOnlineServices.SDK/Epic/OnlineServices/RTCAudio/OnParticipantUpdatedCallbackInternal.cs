namespace Epic.OnlineServices.RTCAudio;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnParticipantUpdatedCallbackInternal : MulticastDelegate
{

	public OnParticipantUpdatedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref ParticipantUpdatedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref ParticipantUpdatedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref ParticipantUpdatedCallbackInfoInternal data) { }

}

