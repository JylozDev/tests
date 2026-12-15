namespace Epic.OnlineServices.KWS;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryPermissionsCallbackInternal : MulticastDelegate
{

	public OnQueryPermissionsCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryPermissionsCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryPermissionsCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryPermissionsCallbackInfoInternal data) { }

}

