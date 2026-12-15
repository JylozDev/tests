namespace Epic.OnlineServices.Friends;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnFriendsUpdateCallbackInternal : MulticastDelegate
{

	public OnFriendsUpdateCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnFriendsUpdateInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnFriendsUpdateInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnFriendsUpdateInfoInternal data) { }

}

