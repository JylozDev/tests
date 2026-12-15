namespace Epic.OnlineServices.RTCAudio;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnUnregisterPlatformUserCallbackInternal : MulticastDelegate
{

	public OnUnregisterPlatformUserCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnUnregisterPlatformUserCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnUnregisterPlatformUserCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnUnregisterPlatformUserCallbackInfoInternal data) { }

}

