namespace Epic.OnlineServices.RTC;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnParticipantStatusChangedCallbackInternal : MulticastDelegate
{

	public OnParticipantStatusChangedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref ParticipantStatusChangedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref ParticipantStatusChangedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref ParticipantStatusChangedCallbackInfoInternal data) { }

}

