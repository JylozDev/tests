namespace Epic.OnlineServices.RTC;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnBlockParticipantCallbackInternal : MulticastDelegate
{

	public OnBlockParticipantCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref BlockParticipantCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref BlockParticipantCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref BlockParticipantCallbackInfoInternal data) { }

}

