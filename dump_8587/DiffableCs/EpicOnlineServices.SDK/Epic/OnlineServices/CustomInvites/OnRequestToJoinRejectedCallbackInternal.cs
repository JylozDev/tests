namespace Epic.OnlineServices.CustomInvites;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnRequestToJoinRejectedCallbackInternal : MulticastDelegate
{

	public OnRequestToJoinRejectedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnRequestToJoinRejectedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnRequestToJoinRejectedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnRequestToJoinRejectedCallbackInfoInternal data) { }

}

