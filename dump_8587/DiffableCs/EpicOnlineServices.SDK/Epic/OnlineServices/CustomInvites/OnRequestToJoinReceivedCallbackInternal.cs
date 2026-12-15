namespace Epic.OnlineServices.CustomInvites;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnRequestToJoinReceivedCallbackInternal : MulticastDelegate
{

	public OnRequestToJoinReceivedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref RequestToJoinReceivedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref RequestToJoinReceivedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref RequestToJoinReceivedCallbackInfoInternal data) { }

}

