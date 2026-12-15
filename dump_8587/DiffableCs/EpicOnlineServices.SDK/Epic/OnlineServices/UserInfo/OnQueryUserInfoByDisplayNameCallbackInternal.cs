namespace Epic.OnlineServices.UserInfo;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryUserInfoByDisplayNameCallbackInternal : MulticastDelegate
{

	public OnQueryUserInfoByDisplayNameCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryUserInfoByDisplayNameCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryUserInfoByDisplayNameCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryUserInfoByDisplayNameCallbackInfoInternal data) { }

}

