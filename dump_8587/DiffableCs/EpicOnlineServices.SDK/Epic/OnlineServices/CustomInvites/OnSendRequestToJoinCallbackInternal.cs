namespace Epic.OnlineServices.CustomInvites;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnSendRequestToJoinCallbackInternal : MulticastDelegate
{

	public OnSendRequestToJoinCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SendRequestToJoinCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SendRequestToJoinCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref SendRequestToJoinCallbackInfoInternal data) { }

}

