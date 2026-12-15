namespace Epic.OnlineServices.RTCAudio;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryInputDevicesInformationCallbackInternal : MulticastDelegate
{

	public OnQueryInputDevicesInformationCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnQueryInputDevicesInformationCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnQueryInputDevicesInformationCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnQueryInputDevicesInformationCallbackInfoInternal data) { }

}

