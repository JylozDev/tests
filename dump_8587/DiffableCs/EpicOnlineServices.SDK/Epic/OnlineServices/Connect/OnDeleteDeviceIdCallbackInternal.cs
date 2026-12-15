namespace Epic.OnlineServices.Connect;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnDeleteDeviceIdCallbackInternal : MulticastDelegate
{

	public OnDeleteDeviceIdCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref DeleteDeviceIdCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref DeleteDeviceIdCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref DeleteDeviceIdCallbackInfoInternal data) { }

}

