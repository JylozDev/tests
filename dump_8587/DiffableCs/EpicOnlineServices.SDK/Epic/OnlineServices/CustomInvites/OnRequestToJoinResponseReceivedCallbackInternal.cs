namespace Epic.OnlineServices.CustomInvites;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnRequestToJoinResponseReceivedCallbackInternal : MulticastDelegate
{

	public OnRequestToJoinResponseReceivedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref RequestToJoinResponseReceivedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref RequestToJoinResponseReceivedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref RequestToJoinResponseReceivedCallbackInfoInternal data) { }

}

