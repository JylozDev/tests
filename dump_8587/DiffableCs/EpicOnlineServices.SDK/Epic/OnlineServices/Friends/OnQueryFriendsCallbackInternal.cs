namespace Epic.OnlineServices.Friends;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryFriendsCallbackInternal : MulticastDelegate
{

	public OnQueryFriendsCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryFriendsCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryFriendsCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryFriendsCallbackInfoInternal data) { }

}

