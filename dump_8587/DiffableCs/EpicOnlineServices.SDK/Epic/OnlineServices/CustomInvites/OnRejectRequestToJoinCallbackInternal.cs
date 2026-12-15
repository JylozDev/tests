namespace Epic.OnlineServices.CustomInvites;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnRejectRequestToJoinCallbackInternal : MulticastDelegate
{

	public OnRejectRequestToJoinCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref RejectRequestToJoinCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref RejectRequestToJoinCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref RejectRequestToJoinCallbackInfoInternal data) { }

}

