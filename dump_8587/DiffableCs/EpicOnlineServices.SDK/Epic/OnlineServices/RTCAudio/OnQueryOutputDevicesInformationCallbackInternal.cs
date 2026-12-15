namespace Epic.OnlineServices.RTCAudio;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryOutputDevicesInformationCallbackInternal : MulticastDelegate
{

	public OnQueryOutputDevicesInformationCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnQueryOutputDevicesInformationCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnQueryOutputDevicesInformationCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnQueryOutputDevicesInformationCallbackInfoInternal data) { }

}

