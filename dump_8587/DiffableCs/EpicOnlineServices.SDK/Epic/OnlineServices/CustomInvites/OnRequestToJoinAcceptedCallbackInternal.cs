namespace Epic.OnlineServices.CustomInvites;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnRequestToJoinAcceptedCallbackInternal : MulticastDelegate
{

	public OnRequestToJoinAcceptedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnRequestToJoinAcceptedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnRequestToJoinAcceptedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnRequestToJoinAcceptedCallbackInfoInternal data) { }

}

