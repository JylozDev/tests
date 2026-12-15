namespace Epic.OnlineServices.IntegratedPlatform;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnUserLoginStatusChangedCallbackInternal : MulticastDelegate
{

	public OnUserLoginStatusChangedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UserLoginStatusChangedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UserLoginStatusChangedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref UserLoginStatusChangedCallbackInfoInternal data) { }

}

