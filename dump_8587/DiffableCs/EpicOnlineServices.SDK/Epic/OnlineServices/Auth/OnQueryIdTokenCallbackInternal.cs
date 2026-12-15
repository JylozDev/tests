namespace Epic.OnlineServices.Auth;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryIdTokenCallbackInternal : MulticastDelegate
{

	public OnQueryIdTokenCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryIdTokenCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryIdTokenCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryIdTokenCallbackInfoInternal data) { }

}

