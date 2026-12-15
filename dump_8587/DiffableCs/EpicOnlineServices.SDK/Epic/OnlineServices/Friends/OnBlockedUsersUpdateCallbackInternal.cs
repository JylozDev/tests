namespace Epic.OnlineServices.Friends;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnBlockedUsersUpdateCallbackInternal : MulticastDelegate
{

	public OnBlockedUsersUpdateCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnBlockedUsersUpdateInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnBlockedUsersUpdateInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnBlockedUsersUpdateInfoInternal data) { }

}

