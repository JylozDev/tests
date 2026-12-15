namespace Epic.OnlineServices.KWS;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnPermissionsUpdateReceivedCallbackInternal : MulticastDelegate
{

	public OnPermissionsUpdateReceivedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref PermissionsUpdateReceivedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref PermissionsUpdateReceivedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref PermissionsUpdateReceivedCallbackInfoInternal data) { }

}

