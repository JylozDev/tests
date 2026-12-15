namespace Epic.OnlineServices.Connect;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnLogoutCallbackInternal : MulticastDelegate
{

	public OnLogoutCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LogoutCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LogoutCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref LogoutCallbackInfoInternal data) { }

}

