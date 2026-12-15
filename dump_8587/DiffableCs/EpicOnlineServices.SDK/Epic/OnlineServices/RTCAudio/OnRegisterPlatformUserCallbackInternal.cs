namespace Epic.OnlineServices.RTCAudio;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnRegisterPlatformUserCallbackInternal : MulticastDelegate
{

	public OnRegisterPlatformUserCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnRegisterPlatformUserCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnRegisterPlatformUserCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnRegisterPlatformUserCallbackInfoInternal data) { }

}

