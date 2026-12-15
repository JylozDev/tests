namespace Epic.OnlineServices.Connect;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnCreateDeviceIdCallbackInternal : MulticastDelegate
{

	public OnCreateDeviceIdCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref CreateDeviceIdCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref CreateDeviceIdCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref CreateDeviceIdCallbackInfoInternal data) { }

}

