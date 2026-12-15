namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnLeaveSessionRequestedCallbackInternal : MulticastDelegate
{

	public OnLeaveSessionRequestedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LeaveSessionRequestedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LeaveSessionRequestedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref LeaveSessionRequestedCallbackInfoInternal data) { }

}

