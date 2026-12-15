namespace Epic.OnlineServices.UserInfo;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryUserInfoByExternalAccountCallbackInternal : MulticastDelegate
{

	public OnQueryUserInfoByExternalAccountCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryUserInfoByExternalAccountCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryUserInfoByExternalAccountCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryUserInfoByExternalAccountCallbackInfoInternal data) { }

}

