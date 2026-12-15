namespace Epic.OnlineServices.IntegratedPlatform;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnUserPreLogoutCallbackInternal : MulticastDelegate
{

	public OnUserPreLogoutCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UserPreLogoutCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override IntegratedPlatformPreLogoutAction EndInvoke(ref UserPreLogoutCallbackInfoInternal data, IAsyncResult result) { }

	public override IntegratedPlatformPreLogoutAction Invoke(ref UserPreLogoutCallbackInfoInternal data) { }

}

