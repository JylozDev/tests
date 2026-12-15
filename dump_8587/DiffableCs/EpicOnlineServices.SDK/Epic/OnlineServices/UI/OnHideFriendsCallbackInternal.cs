namespace Epic.OnlineServices.UI;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnHideFriendsCallbackInternal : MulticastDelegate
{

	public OnHideFriendsCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref HideFriendsCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref HideFriendsCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref HideFriendsCallbackInfoInternal data) { }

}

