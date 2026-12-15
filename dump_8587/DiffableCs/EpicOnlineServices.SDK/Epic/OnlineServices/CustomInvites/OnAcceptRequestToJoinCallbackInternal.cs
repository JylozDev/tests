namespace Epic.OnlineServices.CustomInvites;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnAcceptRequestToJoinCallbackInternal : MulticastDelegate
{

	public OnAcceptRequestToJoinCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref AcceptRequestToJoinCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref AcceptRequestToJoinCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref AcceptRequestToJoinCallbackInfoInternal data) { }

}

