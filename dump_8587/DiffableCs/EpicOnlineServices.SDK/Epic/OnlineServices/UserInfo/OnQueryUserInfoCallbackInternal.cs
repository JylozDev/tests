namespace Epic.OnlineServices.UserInfo;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryUserInfoCallbackInternal : MulticastDelegate
{

	public OnQueryUserInfoCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryUserInfoCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryUserInfoCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryUserInfoCallbackInfoInternal data) { }

}

