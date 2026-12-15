namespace Epic.OnlineServices.Connect;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnTransferDeviceIdAccountCallbackInternal : MulticastDelegate
{

	public OnTransferDeviceIdAccountCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref TransferDeviceIdAccountCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref TransferDeviceIdAccountCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref TransferDeviceIdAccountCallbackInfoInternal data) { }

}

