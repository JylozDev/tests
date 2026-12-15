namespace Epic.OnlineServices.UI;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnShowFriendsCallbackInternal : MulticastDelegate
{

	public OnShowFriendsCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref ShowFriendsCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref ShowFriendsCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref ShowFriendsCallbackInfoInternal data) { }

}

