namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnJoinSessionAcceptedCallbackInternal : MulticastDelegate
{

	public OnJoinSessionAcceptedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref JoinSessionAcceptedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref JoinSessionAcceptedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref JoinSessionAcceptedCallbackInfoInternal data) { }

}

